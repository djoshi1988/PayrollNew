using System;
using PayrollPro.Payrolls;
using Volo.Abp.Application.Dtos;

namespace PayrollPro.Payrolls
{
    public class PayrollRunEmployeeDto : EntityDto<Guid>
    {
        public Guid PayrollRunId { get; set; }
        public Guid EmployeeId { get; set; }
        public string EmployeeNumber { get; set; }
        public string EmployeeName { get; set; }
        public string Department { get; set; }
        public decimal RegularHours { get; set; }
        public decimal OvertimeHours { get; set; }
        public decimal HolidayHours { get; set; }
        public decimal SickHours { get; set; }
        public decimal VacationHours { get; set; }
        public decimal RegularPay { get; set; }
        public decimal OvertimePay { get; set; }
        public decimal HolidayPay { get; set; }
        public decimal GrossPay { get; set; }
        public decimal NetPay { get; set; }
        public decimal FederalTax { get; set; }
        public decimal StateTax { get; set; }
        public decimal SocialSecurityTax { get; set; }
        public decimal MedicareTax { get; set; }
        public decimal OtherDeductions { get; set; }
        public decimal YtdGrossPay { get; set; }
        public decimal YtdNetPay { get; set; }
        public bool HasExceptions { get; set; }
        public bool IsProcessed { get; set; }
        public string Comments { get; set; }
        
        public string StatusDisplay => IsProcessed ? "Processed" : (HasExceptions ? "Exception" : "Pending");
    }
}