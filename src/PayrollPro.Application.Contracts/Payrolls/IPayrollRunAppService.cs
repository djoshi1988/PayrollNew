using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace PayrollPro.Payrolls
{
    public interface IPayrollRunAppService : IApplicationService
    {
        // Basic CRUD operations
        Task<PayrollRunDto> GetAsync(Guid id);
        Task<PagedResultDto<PayrollRunDto>> GetListAsync(GetPayrollRunsInput input);
        Task<PayrollRunDto> CreateAsync(PayrollRunCreateDto input);
        Task<PayrollRunDto> UpdateAsync(Guid id, PayrollRunUpdateDto input);
        Task DeleteAsync(Guid id);
        
        // Payroll processing workflow
        Task<PayrollRunDto> ProcessEmployeesAsync(Guid id);
        Task<PayrollRunDto> SoftLockAsync(Guid id);
        Task<PayrollRunDto> HardLockAsync(Guid id);
        Task<PayrollRunDto> SubmitForApprovalAsync(Guid id);
        Task<PayrollRunDto> ApproveAsync(Guid id, PayrollApprovalSubmitDto input);
        Task<PayrollRunDto> FinalizeAsync(Guid id);
        Task<PayrollRunDto> CreateDisbursementAsync(Guid id);
        Task<PayrollRunDto> ReconcileAsync(Guid id);
        
        // Exception management
        Task<List<PayrollExceptionDto>> GetExceptionsAsync(Guid payrollRunId);
        Task<PayrollExceptionDto> CreateExceptionAsync(PayrollExceptionCreateDto input);
        Task<PayrollExceptionDto> ResolveExceptionAsync(Guid exceptionId, PayrollExceptionResolveDto input);
        
        // Variance analysis
        Task<List<PayrollVarianceDto>> GetVariancesAsync(Guid payrollRunId);
        Task<List<PayrollVarianceDto>> AnalyzeVariancesAsync(Guid payrollRunId);
        
        // Approval management
        Task<List<PayrollApprovalDto>> GetApprovalsAsync(Guid payrollRunId);
        Task<List<PayrollApprovalDto>> GetPendingApprovalsAsync();
        
        // Employee processing
        Task<List<PayrollRunEmployeeDto>> GetEmployeesAsync(Guid payrollRunId);
        Task<PayrollRunEmployeeDto> UpdateEmployeeAsync(Guid employeeId, PayrollRunEmployeeUpdateDto input);
        
        // Reports and exports
        Task<PayrollSummaryDto> GetSummaryAsync(Guid id);
        Task<byte[]> ExportPayrollRegisterAsync(Guid id);
        Task<byte[]> ExportDirectDepositFileAsync(Guid id);
    }
    
    public class GetPayrollRunsInput : PagedAndSortedResultRequestDto
    {
        public string? Filter { get; set; }
        public PayrollRunStatus? Status { get; set; }
        public Guid? CompanyId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
    
    public class PayrollRunEmployeeUpdateDto
    {
        public decimal? RegularHours { get; set; }
        public decimal? OvertimeHours { get; set; }
        public decimal? HolidayHours { get; set; }
        public decimal? SickHours { get; set; }
        public decimal? VacationHours { get; set; }
        public string Comments { get; set; }
    }
    
    public class PayrollSummaryDto
    {
        public Guid PayrollRunId { get; set; }
        public string PayrollRunNumber { get; set; }
        public PayrollRunStatus Status { get; set; }
        public int TotalEmployees { get; set; }
        public int ProcessedEmployees { get; set; }
        public int ExceptionCount { get; set; }
        public decimal TotalGrossPay { get; set; }
        public decimal TotalNetPay { get; set; }
        public decimal TotalTaxes { get; set; }
        public decimal TotalDeductions { get; set; }
        public DateTime PayPeriodStart { get; set; }
        public DateTime PayPeriodEnd { get; set; }
        public DateTime PayDate { get; set; }
        public List<PayrollDepartmentSummaryDto> DepartmentSummaries { get; set; }
    }
    
    public class PayrollDepartmentSummaryDto
    {
        public string Department { get; set; }
        public int EmployeeCount { get; set; }
        public decimal TotalGrossPay { get; set; }
        public decimal TotalNetPay { get; set; }
    }
}