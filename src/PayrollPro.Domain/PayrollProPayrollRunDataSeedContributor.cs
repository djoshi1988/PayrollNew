using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using PayrollPro.Companies;
using PayrollPro.Employees;
using PayrollPro.Payrolls;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Repositories;

namespace PayrollPro
{
    public class PayrollProPayrollRunDataSeedContributor : IDataSeedContributor, ITransientDependency
    {
        private readonly IRepository<PayrollRun, Guid> _payrollRunRepository;
        private readonly IRepository<Company, Guid> _companyRepository;
        private readonly IRepository<Employee, Guid> _employeeRepository;
        private readonly ILogger<PayrollProPayrollRunDataSeedContributor> _logger;

        public PayrollProPayrollRunDataSeedContributor(
            IRepository<PayrollRun, Guid> payrollRunRepository,
            IRepository<Company, Guid> companyRepository,
            IRepository<Employee, Guid> employeeRepository,
            ILogger<PayrollProPayrollRunDataSeedContributor> logger)
        {
            _payrollRunRepository = payrollRunRepository;
            _companyRepository = companyRepository;
            _employeeRepository = employeeRepository;
            _logger = logger;
        }

        public async Task SeedAsync(DataSeedContext context)
        {
            if (await _payrollRunRepository.GetCountAsync() > 0)
            {
                _logger.LogInformation("PayrollRun data already exists. Skipping seeding.");
                return;
            }

            _logger.LogInformation("Seeding PayrollRun data...");

            var companies = await _companyRepository.GetListAsync();
            var allEmployees = await _employeeRepository.GetListAsync();

            var payrollRuns = new List<PayrollRun>();
            var runNumber = 1000;

            foreach (var company in companies)
            {
                var companyEmployees = allEmployees.Where(e => e.CompanyId == company.Id).ToList();
                
                if (!companyEmployees.Any())
                    continue;

                // Create 3 payroll runs per company in different statuses
                var payrollRunsForCompany = new[]
                {
                    // Recent completed payroll run
                    new
                    {
                        Id = Guid.NewGuid(),
                        CompanyId = company.Id,
                        CompanyName = company.Name,
                        PayrollRunNumber = $"PR-{runNumber++}",
                        Description = $"Bi-weekly Payroll - {DateTime.Now.AddDays(-14):MMM dd} to {DateTime.Now:MMM dd}, {DateTime.Now.Year}",
                        RunType = PayrollRunType.Regular,
                        PayPeriodStart = DateTime.Now.AddDays(-13).Date,
                        PayPeriodEnd = DateTime.Now.Date,
                        PayDate = DateTime.Now.AddDays(3).Date,
                        Status = PayrollRunStatus.Finalized,
                        CreationTime = DateTime.Now.AddDays(-5)
                    },
                    // Current payroll run in progress
                    new
                    {
                        Id = Guid.NewGuid(),
                        CompanyId = company.Id,
                        CompanyName = company.Name,
                        PayrollRunNumber = $"PR-{runNumber++}",
                        Description = $"Bi-weekly Payroll - {DateTime.Now.AddDays(1):MMM dd} to {DateTime.Now.AddDays(14):MMM dd}, {DateTime.Now.Year}",
                        RunType = PayrollRunType.Regular,
                        PayPeriodStart = DateTime.Now.AddDays(1).Date,
                        PayPeriodEnd = DateTime.Now.AddDays(14).Date,
                        PayDate = DateTime.Now.AddDays(17).Date,
                        Status = PayrollRunStatus.Processing,
                        CreationTime = DateTime.Now.AddDays(-2)
                    },
                    // Draft payroll run for next period
                    new
                    {
                        Id = Guid.NewGuid(),
                        CompanyId = company.Id,
                        CompanyName = company.Name,
                        PayrollRunNumber = $"PR-{runNumber++}",
                        Description = $"Bi-weekly Payroll - {DateTime.Now.AddDays(15):MMM dd} to {DateTime.Now.AddDays(28):MMM dd}, {DateTime.Now.Year}",
                        RunType = PayrollRunType.Regular,
                        PayPeriodStart = DateTime.Now.AddDays(15).Date,
                        PayPeriodEnd = DateTime.Now.AddDays(28).Date,
                        PayDate = DateTime.Now.AddDays(31).Date,
                        Status = PayrollRunStatus.Draft,
                        CreationTime = DateTime.Now.AddDays(-1)
                    }
                };

                foreach (var runData in payrollRunsForCompany)
                {
                    var payrollRun = new PayrollRun(
                        runData.Id,
                        runData.CompanyId,
                        runData.CompanyName,
                        runData.PayrollRunNumber,
                        runData.Description,
                        runData.RunType,
                        runData.PayPeriodStart,
                        runData.PayPeriodEnd,
                        runData.PayDate
                    );

                    // Set creation time
                    payrollRun.SetProperty("CreationTime", runData.CreationTime);
                    
                    // Add employees to payroll run
                    foreach (var employee in companyEmployees)
                    {
                        payrollRun.AddEmployee(employee);
                    }

                    // Calculate basic totals for demo purposes
                    var totalGrossPay = companyEmployees.Sum(e => Math.Round(e.Salary / 26, 2)); // Bi-weekly gross (assuming 26 pay periods)
                    var totalTaxes = Math.Round(totalGrossPay * 0.25m, 2); // Approximate 25% tax rate
                    var totalDeductions = Math.Round(totalGrossPay * 0.05m, 2); // Approximate 5% other deductions
                    var totalNetPay = totalGrossPay - totalTaxes - totalDeductions;

                    payrollRun.SetProperty("TotalGrossPay", totalGrossPay);
                    payrollRun.SetProperty("TotalTaxes", totalTaxes);
                    payrollRun.SetProperty("TotalDeductions", totalDeductions);
                    payrollRun.SetProperty("TotalNetPay", totalNetPay);
                    payrollRun.SetProperty("TotalEmployees", companyEmployees.Count);
                    payrollRun.SetProperty("ProcessedEmployees", runData.Status == PayrollRunStatus.Draft ? 0 : companyEmployees.Count);
                    payrollRun.SetProperty("ExceptionCount", 0);
                    
                    // Set status-specific dates
                    if (runData.Status == PayrollRunStatus.Finalized)
                    {
                        payrollRun.SetProperty("SoftLockDate", runData.CreationTime.AddDays(1));
                        payrollRun.SetProperty("HardLockDate", runData.CreationTime.AddDays(2));
                        payrollRun.SetProperty("FirstApprovalDate", runData.CreationTime.AddDays(3));
                        payrollRun.SetProperty("FinalApprovalDate", runData.CreationTime.AddDays(4));
                        payrollRun.SetProperty("FinalizedDate", runData.CreationTime.AddDays(5));
                    }
                    else if (runData.Status == PayrollRunStatus.Processing)
                    {
                        // Processing status doesn't have lock dates yet
                    }

                    payrollRuns.Add(payrollRun);
                }
            }

            await _payrollRunRepository.InsertManyAsync(payrollRuns, autoSave: true);

            _logger.LogInformation($"Successfully seeded {payrollRuns.Count} PayrollRun records.");
        }
    }
}