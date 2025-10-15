using System;
using Volo.Abp.Domain.Entities;

namespace PayrollPro.Payrolls
{
    public class PayrollVariance : Entity<Guid>
    {
        public Guid PayrollRunId { get; set; }
        public Guid EmployeeId { get; set; }
        public string EmployeeNumber { get; set; }
        public string EmployeeName { get; set; }
        public string VarianceType { get; set; } // GrossPay, NetPay, Hours, etc.
        public decimal PreviousValue { get; set; }
        public decimal CurrentValue { get; set; }
        public decimal VarianceAmount { get; set; }
        public decimal VariancePercentage { get; set; }
        public bool ExceedsThreshold { get; set; }
        public string Comments { get; set; }
        
        // Navigation Properties
        public virtual PayrollRun PayrollRun { get; set; }
        
        protected PayrollVariance()
        {
        }
        
        public PayrollVariance(
            Guid id,
            Guid payrollRunId,
            Guid employeeId,
            string employeeNumber,
            string employeeName,
            string varianceType,
            decimal previousValue,
            decimal currentValue) : base(id)
        {
            PayrollRunId = payrollRunId;
            EmployeeId = employeeId;
            EmployeeNumber = employeeNumber;
            EmployeeName = employeeName;
            VarianceType = varianceType;
            PreviousValue = previousValue;
            CurrentValue = currentValue;
            VarianceAmount = currentValue - previousValue;
            
            if (previousValue != 0)
                VariancePercentage = (VarianceAmount / previousValue) * 100;
            else
                VariancePercentage = currentValue > 0 ? 100 : 0;
        }
        
        public void CheckThreshold(decimal thresholdPercentage, decimal thresholdAmount)
        {
            ExceedsThreshold = Math.Abs(VariancePercentage) > thresholdPercentage || 
                             Math.Abs(VarianceAmount) > thresholdAmount;
        }
    }
}