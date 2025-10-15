using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Logging;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;
using PayrollPro.Employees;
using PayrollPro.Companies;

namespace PayrollPro.Payrolls
{
    [Authorize]
    public class PayrollRunAppService : ApplicationService, IPayrollRunAppService
    {
        private readonly IPayrollRunRepository _payrollRunRepository;
        private readonly IPayrollExceptionRepository _payrollExceptionRepository;
        private readonly IPayrollVarianceRepository _payrollVarianceRepository;
        private readonly IPayrollApprovalRepository _payrollApprovalRepository;
        private readonly IRepository<Employee, Guid> _employeeRepository;
        private readonly IRepository<Company, Guid> _companyRepository;
        
        public PayrollRunAppService(
            IPayrollRunRepository payrollRunRepository,
            IPayrollExceptionRepository payrollExceptionRepository,
            IPayrollVarianceRepository payrollVarianceRepository,
            IPayrollApprovalRepository payrollApprovalRepository,
            IRepository<Employee, Guid> employeeRepository,
            IRepository<Company, Guid> companyRepository)
        {
            _payrollRunRepository = payrollRunRepository;
            _payrollExceptionRepository = payrollExceptionRepository;
            _payrollVarianceRepository = payrollVarianceRepository;
            _payrollApprovalRepository = payrollApprovalRepository;
            _employeeRepository = employeeRepository;
            _companyRepository = companyRepository;
        }
        
        public async Task<PayrollRunDto> GetAsync(Guid id)
        {
            var payrollRun = await _payrollRunRepository.GetWithDetailsAsync(id);
            return ObjectMapper.Map<PayrollRun, PayrollRunDto>(payrollRun);
        }
        
        public async Task<PagedResultDto<PayrollRunDto>> GetListAsync(GetPayrollRunsInput input)
        {
            var payrollRuns = await _payrollRunRepository.GetListWithDetailsAsync(
                input.SkipCount,
                input.MaxResultCount,
                input.Sorting,
                input.Filter);
                
            var totalCount = await _payrollRunRepository.GetCountAsync();
            
            return new PagedResultDto<PayrollRunDto>(
                totalCount,
                ObjectMapper.Map<List<PayrollRun>, List<PayrollRunDto>>(payrollRuns));
        }
        
        public async Task<PayrollRunDto> CreateAsync(PayrollRunCreateDto input)
        {
            var company = await _companyRepository.GetAsync(input.CompanyId);
            
            // Check for existing payroll run in the same period
            var exists = await _payrollRunRepository.ExistsForPeriodAsync(
                input.CompanyId, 
                input.PayPeriodStart, 
                input.PayPeriodEnd);
                
            if (exists)
            {
                throw new UserFriendlyException("A payroll run already exists for this pay period.");
            }
            
            var payrollRunNumber = await GeneratePayrollRunNumberAsync(input.CompanyId);
            
            var payrollRun = new PayrollRun(
                GuidGenerator.Create(),
                input.CompanyId,
                company.Name,
                payrollRunNumber,
                input.Description,
                input.RunType,
                input.PayPeriodStart,
                input.PayPeriodEnd,
                input.PayDate);
                
            // Add employees to the payroll run
            if (input.IncludeAllActiveEmployees)
            {
                var employees = await _employeeRepository.GetListAsync(e => e.CompanyId == input.CompanyId && e.Status == EmployeeStatus.Active);
                foreach (var employee in employees)
                {
                    payrollRun.AddEmployee(employee);
                }
            }
            else if (input.EmployeeIds?.Any() == true)
            {
                var employees = await _employeeRepository.GetListAsync(e => input.EmployeeIds.Contains(e.Id));
                foreach (var employee in employees)
                {
                    payrollRun.AddEmployee(employee);
                }
            }
            
            await _payrollRunRepository.InsertAsync(payrollRun);
            return ObjectMapper.Map<PayrollRun, PayrollRunDto>(payrollRun);
        }
        
        public async Task<PayrollRunDto> UpdateAsync(Guid id, PayrollRunUpdateDto input)
        {
            var payrollRun = await _payrollRunRepository.GetAsync(id);
            
            if (payrollRun.Status != PayrollRunStatus.Draft)
            {
                throw new UserFriendlyException("Cannot update payroll run that is not in Draft status.");
            }
            
            if (!string.IsNullOrEmpty(input.Description))
                payrollRun.UpdateDescription(input.Description);
                
            if (input.PayDate.HasValue)
                payrollRun.UpdatePayDate(input.PayDate.Value);
                
            await _payrollRunRepository.UpdateAsync(payrollRun);
            return ObjectMapper.Map<PayrollRun, PayrollRunDto>(payrollRun);
        }
        
        public async Task DeleteAsync(Guid id)
        {
            var payrollRun = await _payrollRunRepository.GetAsync(id);
            
            if (payrollRun.Status != PayrollRunStatus.Draft)
            {
                throw new UserFriendlyException("Cannot delete payroll run that is not in Draft status.");
            }
            
            await _payrollRunRepository.DeleteAsync(id);
        }
        
        public async Task<PayrollRunDto> ProcessEmployeesAsync(Guid id)
        {
            var payrollRun = await _payrollRunRepository.GetWithDetailsAsync(id);
            
            Logger.LogInformation($"DEBUG: ProcessEmployeesAsync called for PayrollRun ID: {id}");
            Logger.LogInformation($"DEBUG: PayrollRun Company ID: {payrollRun.CompanyId}");
            Logger.LogInformation($"DEBUG: Current PayrollRun Status: {payrollRun.Status}");
            Logger.LogInformation($"DEBUG: Current Employees Count: {payrollRun.Employees.Count}");
            
            if (payrollRun.Status != PayrollRunStatus.Draft)
            {
                throw new UserFriendlyException("Cannot process employees for payroll run that is not in Draft status.");
            }
            
            // If no employees are in the payroll run yet, add all active employees from the company
            if (payrollRun.Employees.Count == 0)
            {
                Logger.LogInformation($"DEBUG: No employees in payroll run, searching for active employees in company {payrollRun.CompanyId}");
                
                var activeEmployees = await _employeeRepository.GetListAsync(e => 
                    e.CompanyId == payrollRun.CompanyId && e.Status == EmployeeStatus.Active);
                
                Logger.LogInformation($"DEBUG: Found {activeEmployees.Count} active employees for company {payrollRun.CompanyId}");
                
                foreach (var employee in activeEmployees)
                {
                    Logger.LogInformation($"DEBUG: Adding employee {employee.FullName} (ID: {employee.Id}) to payroll run");
                    payrollRun.AddEmployee(employee);
                }
                
                Logger.LogInformation($"DEBUG: After adding employees, PayrollRun.Employees.Count = {payrollRun.Employees.Count}");
                
                if (activeEmployees.Count == 0)
                {
                    throw new UserFriendlyException("No active employees found for this company.");
                }
            }
            
            // Process each employee
            foreach (var employee in payrollRun.Employees)
            {
                await ProcessEmployeePayrollAsync(payrollRun, employee);
            }
            
            // Update status to Processing
            payrollRun.Status = PayrollRunStatus.Processing;
            
            // Update totals
            payrollRun.CalculateTotals();
            
            await _payrollRunRepository.UpdateAsync(payrollRun);
            return ObjectMapper.Map<PayrollRun, PayrollRunDto>(payrollRun);
        }
        
        public async Task<PayrollRunDto> SoftLockAsync(Guid id)
        {
            var payrollRun = await _payrollRunRepository.GetWithDetailsAsync(id);
            payrollRun.SoftLock();
            await _payrollRunRepository.UpdateAsync(payrollRun);
            return ObjectMapper.Map<PayrollRun, PayrollRunDto>(payrollRun);
        }
        
        public async Task<PayrollRunDto> HardLockAsync(Guid id)
        {
            var payrollRun = await _payrollRunRepository.GetWithDetailsAsync(id);
            payrollRun.HardLock();
            await _payrollRunRepository.UpdateAsync(payrollRun);
            return ObjectMapper.Map<PayrollRun, PayrollRunDto>(payrollRun);
        }
        
        public async Task<PayrollRunDto> SubmitForApprovalAsync(Guid id)
        {
            var payrollRun = await _payrollRunRepository.GetWithDetailsAsync(id);
            
            // Check for unresolved exceptions
            var unresolvedCount = await _payrollExceptionRepository.GetUnresolvedCountAsync(id);
            if (unresolvedCount > 0)
            {
                throw new UserFriendlyException($"Cannot submit for approval with {unresolvedCount} unresolved exceptions.");
            }
            
            payrollRun.SubmitForApproval();
            
            // Create approval records
            var firstApproval = new PayrollApproval(
                GuidGenerator.Create(),
                id,
                ApprovalType.PayrollLead,
                1);
                
            var finalApproval = new PayrollApproval(
                GuidGenerator.Create(),
                id,
                ApprovalType.Finance,
                2);
                
            await _payrollApprovalRepository.InsertAsync(firstApproval);
            await _payrollApprovalRepository.InsertAsync(finalApproval);
            await _payrollRunRepository.UpdateAsync(payrollRun);
            
            return ObjectMapper.Map<PayrollRun, PayrollRunDto>(payrollRun);
        }
        
        public async Task<PayrollRunDto> ApproveAsync(Guid id, PayrollApprovalSubmitDto input)
        {
            var payrollRun = await _payrollRunRepository.GetWithDetailsAsync(id);
            var nextApproval = await _payrollApprovalRepository.GetNextPendingApprovalAsync(id);
            
            if (nextApproval == null)
            {
                throw new UserFriendlyException("No pending approvals found.");
            }
            
            nextApproval.Approve(
                CurrentUser?.Id ?? Guid.Empty,
                CurrentUser?.Name ?? "System",
                input.ApprovalComments,
                input.ApprovalSignature);
                
            await _payrollApprovalRepository.UpdateAsync(nextApproval);
            
            // Check if all approvals are complete
            var hasPendingApprovals = await _payrollApprovalRepository.HasPendingApprovalsAsync(id);
            if (!hasPendingApprovals)
            {
                payrollRun.Approve();
                await _payrollRunRepository.UpdateAsync(payrollRun);
            }
            
            return ObjectMapper.Map<PayrollRun, PayrollRunDto>(payrollRun);
        }
        
        public async Task<PayrollRunDto> FinalizeAsync(Guid id)
        {
            var payrollRun = await _payrollRunRepository.GetWithDetailsAsync(id);
            payrollRun.FinalizePayroll();
            await _payrollRunRepository.UpdateAsync(payrollRun);
            return ObjectMapper.Map<PayrollRun, PayrollRunDto>(payrollRun);
        }
        
        public async Task<PayrollRunDto> CreateDisbursementAsync(Guid id)
        {
            var payrollRun = await _payrollRunRepository.GetWithDetailsAsync(id);
            payrollRun.Disburse();
            await _payrollRunRepository.UpdateAsync(payrollRun);
            return ObjectMapper.Map<PayrollRun, PayrollRunDto>(payrollRun);
        }
        
        public async Task<PayrollRunDto> ReconcileAsync(Guid id)
        {
            var payrollRun = await _payrollRunRepository.GetWithDetailsAsync(id);
            payrollRun.Reconcile();
            await _payrollRunRepository.UpdateAsync(payrollRun);
            return ObjectMapper.Map<PayrollRun, PayrollRunDto>(payrollRun);
        }
        
        // Exception management methods
        public async Task<List<PayrollExceptionDto>> GetExceptionsAsync(Guid payrollRunId)
        {
            var exceptions = await _payrollExceptionRepository.GetByPayrollRunAsync(payrollRunId);
            return ObjectMapper.Map<List<PayrollException>, List<PayrollExceptionDto>>(exceptions);
        }
        
        public async Task<PayrollExceptionDto> CreateExceptionAsync(PayrollExceptionCreateDto input)
        {
            var exception = new PayrollException(
                GuidGenerator.Create(),
                input.PayrollRunId,
                input.ExceptionType,
                input.ExceptionDescription,
                input.Details ?? "",
                "High");
                
            await _payrollExceptionRepository.InsertAsync(exception);
            return ObjectMapper.Map<PayrollException, PayrollExceptionDto>(exception);
        }
        
        public async Task<PayrollExceptionDto> ResolveExceptionAsync(Guid exceptionId, PayrollExceptionResolveDto input)
        {
            var exception = await _payrollExceptionRepository.GetAsync(exceptionId);
            exception.Resolve(input.ResolutionNotes, CurrentUser?.Id ?? Guid.Empty);
            await _payrollExceptionRepository.UpdateAsync(exception);
            return ObjectMapper.Map<PayrollException, PayrollExceptionDto>(exception);
        }
        
        // Variance analysis methods
        public async Task<List<PayrollVarianceDto>> GetVariancesAsync(Guid payrollRunId)
        {
            var variances = await _payrollVarianceRepository.GetByPayrollRunAsync(payrollRunId);
            return ObjectMapper.Map<List<PayrollVariance>, List<PayrollVarianceDto>>(variances);
        }
        
        public async Task<List<PayrollVarianceDto>> AnalyzeVariancesAsync(Guid payrollRunId)
        {
            // Implementation for variance analysis
            var variances = new List<PayrollVariance>();
            // Add variance analysis logic here
            
            return ObjectMapper.Map<List<PayrollVariance>, List<PayrollVarianceDto>>(variances);
        }
        
        // Approval management methods
        public async Task<List<PayrollApprovalDto>> GetApprovalsAsync(Guid payrollRunId)
        {
            var approvals = await _payrollApprovalRepository.GetByPayrollRunAsync(payrollRunId);
            return ObjectMapper.Map<List<PayrollApproval>, List<PayrollApprovalDto>>(approvals);
        }
        
        public async Task<List<PayrollApprovalDto>> GetPendingApprovalsAsync()
        {
            var approvals = await _payrollApprovalRepository.GetPendingApprovalsAsync();
            return ObjectMapper.Map<List<PayrollApproval>, List<PayrollApprovalDto>>(approvals);
        }
        
        // Employee processing methods
        public async Task<List<PayrollRunEmployeeDto>> GetEmployeesAsync(Guid payrollRunId)
        {
            Logger.LogInformation($"DEBUG: GetEmployeesAsync called for PayrollRun ID: {payrollRunId}");
            
            var payrollRun = await _payrollRunRepository.GetWithDetailsAsync(payrollRunId);
            Logger.LogInformation($"DEBUG: PayrollRun loaded. Status: {payrollRun.Status}, Employees count: {payrollRun.Employees?.Count ?? 0}");
            
            if (payrollRun.Employees?.Any() == true)
            {
                Logger.LogInformation($"DEBUG: Found {payrollRun.Employees.Count} employees. First employee: {payrollRun.Employees.First().FullName}");
            }
            else
            {
                Logger.LogWarning("DEBUG: No employees found in PayrollRun.Employees collection");
            }
            
            var employeesList = payrollRun.Employees?.ToList() ?? new List<PayrollRunEmployee>();
            var result = ObjectMapper.Map<List<PayrollRunEmployee>, List<PayrollRunEmployeeDto>>(employeesList);
            Logger.LogInformation($"DEBUG: Mapped result count: {result.Count}");
            
            return result;
        }
        
        public async Task<PayrollRunEmployeeDto> UpdateEmployeeAsync(Guid employeeId, PayrollRunEmployeeUpdateDto input)
        {
            // Implementation for updating employee payroll data
            throw new NotImplementedException();
        }
        
        // Reports and exports
        public async Task<PayrollSummaryDto> GetSummaryAsync(Guid id)
        {
            var payrollRun = await _payrollRunRepository.GetWithDetailsAsync(id);
            
            var summary = new PayrollSummaryDto
            {
                PayrollRunId = payrollRun.Id,
                PayrollRunNumber = payrollRun.PayrollRunNumber,
                Status = payrollRun.Status,
                TotalEmployees = payrollRun.TotalEmployees,
                ProcessedEmployees = payrollRun.ProcessedEmployees,
                ExceptionCount = payrollRun.ExceptionCount,
                TotalGrossPay = payrollRun.TotalGrossPay,
                TotalNetPay = payrollRun.TotalNetPay,
                TotalTaxes = payrollRun.TotalTaxes,
                TotalDeductions = payrollRun.TotalDeductions,
                PayPeriodStart = payrollRun.PayPeriodStart,
                PayPeriodEnd = payrollRun.PayPeriodEnd,
                PayDate = payrollRun.PayDate
            };
            
            return summary;
        }
        
        public async Task<byte[]> ExportPayrollRegisterAsync(Guid id)
        {
            // Implementation for exporting payroll register
            throw new NotImplementedException();
        }
        
        public async Task<byte[]> ExportDirectDepositFileAsync(Guid id)
        {
            // Implementation for exporting direct deposit file
            throw new NotImplementedException();
        }
        
        private async Task<string> GeneratePayrollRunNumberAsync(Guid companyId)
        {
            var company = await _companyRepository.GetAsync(companyId);
            var year = DateTime.Now.Year;
            var count = await _payrollRunRepository.GetCountAsync();
            return $"PR-{company.Code}-{year}-{(count + 1):D4}";
        }
        
        private async Task ProcessEmployeePayrollAsync(PayrollRun payrollRun, PayrollRunEmployee employee)
        {
            // Implementation for processing individual employee payroll
            // This would include timesheet processing, pay calculations, tax calculations, etc.
            employee.MarkAsProcessed();
        }
    }
}