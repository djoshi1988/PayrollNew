using System;
using Volo.Abp.Domain.Entities;

namespace PayrollPro.Payrolls
{
    public class PayrollRunEmployee : Entity<Guid>
    {
        public Guid PayrollRunId { get; set; }
        public Guid EmployeeId { get; set; }
        public string EmployeeNumber { get; set; }
        public string FullName { get; set; }
        
        // Pay Calculations
        public decimal RegularHours { get; set; }
        public decimal OvertimeHours { get; set; }
        public decimal HourlyRate { get; set; }
        public decimal GrossPay { get; set; }
        public decimal NetPay { get; set; }
        
        // Deductions
        public decimal FederalTax { get; set; }
        public decimal ProvincialTax { get; set; }
        public decimal StateTax { get; set; }
        public decimal SocialSecurityTax { get; set; }
        public decimal MedicareTax { get; set; }
        public decimal CppContribution { get; set; }
        public decimal EiContribution { get; set; }
        public decimal BenefitDeductions { get; set; }
        public decimal OtherDeductions { get; set; }
        
        // YTD Totals
        public decimal YtdGross { get; set; }
        public decimal YtdCpp { get; set; }
        public decimal YtdEi { get; set; }
        public decimal YtdFederalTax { get; set; }
        public decimal YtdProvincialTax { get; set; }
        
        // Status
        public bool HasExceptions { get; set; }
        public bool IsProcessed { get; set; }
        public DateTime? ProcessedDate { get; set; }
        
        // Bank Information
        public string BankTransitNumber { get; set; }
        public string BankAccountNumber { get; set; }
        
        // Navigation Properties
        public virtual PayrollRun PayrollRun { get; set; }
        
        protected PayrollRunEmployee()
        {
        }
        
        public PayrollRunEmployee(
            Guid id,
            Guid payrollRunId,
            Guid employeeId,
            string employeeNumber,
            string fullName) : base(id)
        {
            PayrollRunId = payrollRunId;
            EmployeeId = employeeId;
            EmployeeNumber = employeeNumber;
            FullName = fullName;
            HasExceptions = false;
            IsProcessed = false;
            BankTransitNumber = "000000000"; // Default bank transit number
            BankAccountNumber = "0000000000"; // Default bank account number
        }
        
        public PayrollRunEmployee(
            Guid payrollRunId,
            Guid employeeId,
            string employeeNumber,
            string fullName,
            decimal hourlyRate,
            string department) : this()
        {
            Id = Guid.NewGuid();
            PayrollRunId = payrollRunId;
            EmployeeId = employeeId;
            EmployeeNumber = employeeNumber;
            FullName = fullName;
            HourlyRate = hourlyRate;
            HasExceptions = false;
            IsProcessed = false;
            BankTransitNumber = "000000000"; // Default bank transit number
            BankAccountNumber = "0000000000"; // Default bank account number
        }
        
        public void MarkAsProcessed()
        {
            IsProcessed = true;
            ProcessedDate = DateTime.UtcNow;
        }
        
        public void MarkException()
        {
            HasExceptions = true;
        }
        
        public void ClearException()
        {
            HasExceptions = false;
        }
    }
}