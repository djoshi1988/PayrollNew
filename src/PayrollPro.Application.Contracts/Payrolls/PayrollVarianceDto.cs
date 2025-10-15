using System;
using PayrollPro.Payrolls;
using Volo.Abp.Application.Dtos;

namespace PayrollPro.Payrolls
{
    public class PayrollVarianceDto : EntityDto<Guid>
    {
        public Guid PayrollRunId { get; set; }
        public Guid EmployeeId { get; set; }
        public string EmployeeNumber { get; set; }
        public string EmployeeName { get; set; }
        public string VarianceType { get; set; }
        public decimal PreviousValue { get; set; }
        public decimal CurrentValue { get; set; }
        public decimal VarianceAmount { get; set; }
        public decimal VariancePercentage { get; set; }
        public bool ExceedsThreshold { get; set; }
        public string Comments { get; set; }
        
        public string VarianceAmountDisplay => VarianceAmount >= 0 ? $"+${VarianceAmount:N2}" : $"-${Math.Abs(VarianceAmount):N2}";
        public string VariancePercentageDisplay => VariancePercentage >= 0 ? $"+{VariancePercentage:N1}%" : $"{VariancePercentage:N1}%";
        public string SeverityDisplay => ExceedsThreshold ? "High" : "Normal";
    }
}