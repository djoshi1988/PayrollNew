using System;
using System.ComponentModel.DataAnnotations;
using PayrollPro.Payrolls;
using Volo.Abp.Application.Dtos;

namespace PayrollPro.Payrolls
{
    public class PayrollExceptionDto : FullAuditedEntityDto<Guid>
    {
        public Guid PayrollRunId { get; set; }
        public Guid EmployeeId { get; set; }
        public string EmployeeNumber { get; set; }
        public string EmployeeName { get; set; }
        public PayrollExceptionType ExceptionType { get; set; }
        public string ExceptionDescription { get; set; }
        public string Details { get; set; }
        public decimal? AffectedAmount { get; set; }
        public bool IsResolved { get; set; }
        public DateTime? ResolvedDate { get; set; }
        public string ResolutionNotes { get; set; }
        public Guid? ResolvedBy { get; set; }
        public string ResolvedByName { get; set; }
        
        public string ExceptionTypeDisplay => ExceptionType.ToString();
        public string StatusDisplay => IsResolved ? "Resolved" : "Open";
        public string SeverityDisplay => GetSeverityDisplay();
        
        private string GetSeverityDisplay()
        {
            return ExceptionType switch
            {
                PayrollExceptionType.InvalidEmployeeData => "High",
                PayrollExceptionType.InvalidPayRate => "High",
                PayrollExceptionType.ExcessiveHours => "Medium",
                PayrollExceptionType.MissingDeductions => "Medium",
                PayrollExceptionType.TaxCalculationError => "High",
                PayrollExceptionType.BankingInformationMissing => "High",
                PayrollExceptionType.SystemError => "High",
                PayrollExceptionType.ComplianceViolation => "High",
                PayrollExceptionType.DataIntegrityIssue => "Medium",
                PayrollExceptionType.ApprovalRequired => "Low",
                _ => "Medium"
            };
        }
    }
    
    public class PayrollExceptionCreateDto
    {
        [Required]
        public Guid PayrollRunId { get; set; }
        
        [Required]
        public Guid EmployeeId { get; set; }
        
        [Required]
        public PayrollExceptionType ExceptionType { get; set; }
        
        [Required]
        [MaxLength(500)]
        public string ExceptionDescription { get; set; }
        
        [MaxLength(1000)]
        public string Details { get; set; }
        
        public decimal? AffectedAmount { get; set; }
    }
    
    public class PayrollExceptionResolveDto
    {
        [Required]
        [MaxLength(1000)]
        public string ResolutionNotes { get; set; }
    }
}