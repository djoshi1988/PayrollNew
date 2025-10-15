using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using PayrollPro.Payrolls;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Validation;

namespace PayrollPro.Payrolls
{
    public class PayrollRunDto : FullAuditedEntityDto<Guid>
    {
        public Guid CompanyId { get; set; }
        public string CompanyName { get; set; }
        public string PayrollRunNumber { get; set; }
        public string Description { get; set; }
        public PayrollRunType RunType { get; set; }
        public PayrollRunStatus Status { get; set; }
        public DateTime PayPeriodStart { get; set; }
        public DateTime PayPeriodEnd { get; set; }
        public DateTime PayDate { get; set; }
        public decimal TotalGrossPay { get; set; }
        public decimal TotalNetPay { get; set; }
        public decimal TotalDeductions { get; set; }
        public decimal TotalTaxes { get; set; }
        public int TotalEmployees { get; set; }
        public int ProcessedEmployees { get; set; }
        public int ExceptionCount { get; set; }
        public DateTime? SoftLockDate { get; set; }
        public DateTime? HardLockDate { get; set; }
        public DateTime? FirstApprovalDate { get; set; }
        public DateTime? FinalApprovalDate { get; set; }
        public DateTime? FinalizedDate { get; set; }
        public DateTime? DisbursementDate { get; set; }
        public string AuditTrail { get; set; }
        
        public List<PayrollRunEmployeeDto> Employees { get; set; }
        public List<PayrollExceptionDto> Exceptions { get; set; }
        public List<PayrollVarianceDto> Variances { get; set; }
        public List<PayrollApprovalDto> Approvals { get; set; }
    }
}