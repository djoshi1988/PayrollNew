using System;
using System.ComponentModel.DataAnnotations;
using PayrollPro.Payrolls;
using Volo.Abp.Application.Dtos;

namespace PayrollPro.Payrolls
{
    public class PayrollRunCreateDto
    {
        [Required]
        public Guid CompanyId { get; set; }
        
        [Required]
        [MaxLength(100)]
        public string Description { get; set; }
        
        [Required]
        public PayrollRunType RunType { get; set; }
        
        [Required]
        public DateTime PayPeriodStart { get; set; }
        
        [Required]
        public DateTime PayPeriodEnd { get; set; }
        
        [Required]
        public DateTime PayDate { get; set; }
        
        public bool IncludeAllActiveEmployees { get; set; } = true;
        public Guid[] EmployeeIds { get; set; }
    }
    
    public class PayrollRunUpdateDto
    {
        [MaxLength(100)]
        public string Description { get; set; }
        
        public DateTime? PayDate { get; set; }
        
        public string Comments { get; set; }
    }
}