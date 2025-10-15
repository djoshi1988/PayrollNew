using System;
using System.Collections.Generic;
using System.Linq;
using PayrollPro.Employees;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;

namespace PayrollPro.Payrolls
{
    public class PayrollRun : FullAuditedAggregateRoot<Guid>
    {
        public Guid CompanyId { get; set; }
        public string CompanyName { get; set; }
        public string PayrollRunNumber { get; set; }
        public string Description { get; set; }
        public PayrollRunType RunType { get; set; }
        public PayrollRunStatus Status { get; set; }
        
        // Pay Period Information
        public DateTime PayPeriodStart { get; set; }
        public DateTime PayPeriodEnd { get; set; }
        public DateTime PayDate { get; set; }
        
        // Financial Totals
        public decimal TotalGrossPay { get; set; }
        public decimal TotalNetPay { get; set; }
        public decimal TotalDeductions { get; set; }
        public decimal TotalTaxes { get; set; }
        
        // Employee and Exception Counts
        public int TotalEmployees { get; set; }
        public int ProcessedEmployees { get; set; }
        public int ExceptionCount { get; set; }
        
        // Workflow Status Dates
        public DateTime? SoftLockDate { get; set; }
        public DateTime? HardLockDate { get; set; }
        public DateTime? FirstApprovalDate { get; set; }
        public DateTime? FinalApprovalDate { get; set; }
        public DateTime? FinalizedDate { get; set; }
        public DateTime? DisbursementDate { get; set; }
        
        // Audit Trail
        public string AuditTrail { get; set; }
        
        // Navigation Properties
        public virtual ICollection<PayrollRunEmployee> Employees { get; set; }
        public virtual ICollection<PayrollException> Exceptions { get; set; }
        public virtual ICollection<PayrollVariance> Variances { get; set; }
        public virtual ICollection<PayrollApproval> Approvals { get; set; }
        
        protected PayrollRun()
        {
            Employees = new List<PayrollRunEmployee>();
            Exceptions = new List<PayrollException>();
            Variances = new List<PayrollVariance>();
            Approvals = new List<PayrollApproval>();
            AuditTrail = "";
        }
        
        public PayrollRun(
            Guid id,
            Guid companyId,
            string companyName,
            string payrollRunNumber,
            string description,
            PayrollRunType runType,
            DateTime payPeriodStart,
            DateTime payPeriodEnd,
            DateTime payDate) : base(id)
        {
            CompanyId = companyId;
            CompanyName = companyName;
            PayrollRunNumber = payrollRunNumber;
            Description = description;
            RunType = runType;
            PayPeriodStart = payPeriodStart;
            PayPeriodEnd = payPeriodEnd;
            PayDate = payDate;
            Status = PayrollRunStatus.Draft;
            
            Employees = new List<PayrollRunEmployee>();
            Exceptions = new List<PayrollException>();
            Variances = new List<PayrollVariance>();
            Approvals = new List<PayrollApproval>();
            AuditTrail = $"Payroll run created at {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss} UTC";
        }
        
        public void AddEmployee(Employee employee)
        {
            if (Status != PayrollRunStatus.Draft)
                throw new BusinessException("Cannot add employees to non-draft payroll run");
                
            var payrollEmployee = new PayrollRunEmployee(
                Id,
                employee.Id,
                employee.EmployeeId,
                employee.FullName,
                employee.Salary / 2080, // Convert annual salary to hourly rate (assuming 2080 hours per year)
                employee.Department);
                
            Employees.Add(payrollEmployee);
            TotalEmployees = Employees.Count;
            
            AddAuditEntry($"Employee {employee.FullName} added to payroll run");
        }
        
        public void SoftLock()
        {
            if (Status != PayrollRunStatus.Processing)
                throw new BusinessException("Can only soft lock processing payroll runs");
            
            Status = PayrollRunStatus.SoftLocked;
            SoftLockDate = DateTime.UtcNow;
            AddAuditEntry("Payroll run soft locked for review");
        }
        
        public void HardLock()
        {
            if (Status != PayrollRunStatus.SoftLocked)
                throw new BusinessException("Can only hard lock soft-locked payroll runs");
            
            Status = PayrollRunStatus.HardLocked;
            HardLockDate = DateTime.UtcNow;
            AddAuditEntry("Payroll run hard locked - no further changes allowed");
        }
        
        public void SubmitForApproval()
        {
            if (Status != PayrollRunStatus.HardLocked)
                throw new BusinessException("Can only submit hard-locked payroll runs for approval");
            
            Status = PayrollRunStatus.PendingFirstApproval;
            AddAuditEntry("Payroll run submitted for first approval");
        }
        
        public void Approve()
        {
            if (Status == PayrollRunStatus.PendingFirstApproval)
            {
                Status = PayrollRunStatus.PendingFinalApproval;
                FirstApprovalDate = DateTime.UtcNow;
                AddAuditEntry("First approval completed");
            }
            else if (Status == PayrollRunStatus.PendingFinalApproval)
            {
                Status = PayrollRunStatus.Approved;
                FinalApprovalDate = DateTime.UtcNow;
                AddAuditEntry("Final approval completed");
            }
            else
            {
                throw new BusinessException("Invalid status for approval");
            }
        }
        
        public void FinalizePayroll()
        {
            if (Status != PayrollRunStatus.Approved)
                throw new BusinessException("Can only finalize approved payroll runs");
            
            Status = PayrollRunStatus.Finalized;
            FinalizedDate = DateTime.UtcNow;
            AddAuditEntry("Payroll run finalized");
        }
        
        public void Disburse()
        {
            if (Status != PayrollRunStatus.Finalized)
                throw new BusinessException("Can only disburse finalized payroll runs");
            
            Status = PayrollRunStatus.Disbursed;
            DisbursementDate = DateTime.UtcNow;
            AddAuditEntry("Payroll disbursement completed");
        }
        
        public void Reconcile()
        {
            if (Status != PayrollRunStatus.Disbursed)
                throw new BusinessException("Can only reconcile disbursed payroll runs");
            
            Status = PayrollRunStatus.Reconciled;
            AddAuditEntry("Payroll run reconciled");
        }
        
        public void UpdateDescription(string description)
        {
            if (Status != PayrollRunStatus.Draft)
                throw new BusinessException("Cannot update description of non-draft payroll run");
                
            Description = description;
            AddAuditEntry($"Description updated to: {description}");
        }
        
        public void UpdatePayDate(DateTime payDate)
        {
            if (Status != PayrollRunStatus.Draft)
                throw new BusinessException("Cannot update pay date of non-draft payroll run");
                
            PayDate = payDate;
            AddAuditEntry($"Pay date updated to: {payDate:yyyy-MM-dd}");
        }
        
        public void CalculateTotals()
        {
            TotalGrossPay = Employees.Sum(e => e.GrossPay);
            TotalNetPay = Employees.Sum(e => e.NetPay);
            TotalDeductions = Employees.Sum(e => e.FederalTax + e.StateTax + e.SocialSecurityTax + e.MedicareTax + e.OtherDeductions);
            TotalTaxes = Employees.Sum(e => e.FederalTax + e.StateTax + e.SocialSecurityTax + e.MedicareTax);
            ProcessedEmployees = Employees.Count(e => e.IsProcessed);
            ExceptionCount = Employees.Count(e => e.HasExceptions);
            
            AddAuditEntry($"Totals calculated - Gross: {TotalGrossPay:C}, Net: {TotalNetPay:C}");
        }
        
        private void AddAuditEntry(string entry)
        {
            var timestamp = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
            AuditTrail += $"\n{timestamp} UTC: {entry}";
        }
    }
}