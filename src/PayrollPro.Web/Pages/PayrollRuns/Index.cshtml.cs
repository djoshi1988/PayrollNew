using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using PayrollPro.Companies;
using PayrollPro.Payrolls;
using Volo.Abp.Application.Dtos;

namespace PayrollPro.Web.Pages.PayrollRuns
{
    public class IndexModel : PageModel
    {
        private readonly IPayrollRunAppService _payrollRunAppService;
        private readonly ICompanyAppService _companyAppService;

        public IndexModel(IPayrollRunAppService payrollRunAppService, ICompanyAppService companyAppService)
        {
            _payrollRunAppService = payrollRunAppService;
            _companyAppService = companyAppService;
        }

        public List<CompanyDto> Companies { get; set; }
        
        [BindProperty]
        public CreatePayrollRunViewModel NewPayrollRun { get; set; }

        public async Task OnGetAsync()
        {
            var companiesResult = await _companyAppService.GetListAsync(new PagedAndSortedResultRequestDto { MaxResultCount = 1000 });
            Companies = companiesResult?.Items?.ToList() ?? new List<CompanyDto>();
            NewPayrollRun = new CreatePayrollRunViewModel();
        }

        public class CreatePayrollRunViewModel
        {
            [Required]
            [Display(Name = "Company")]
            public Guid CompanyId { get; set; }

            [Required]
            [Display(Name = "Run Type")]
            public PayrollRunType RunType { get; set; } = PayrollRunType.Regular;

            [Required]
            [StringLength(100)]
            [Display(Name = "Description")]
            public string Description { get; set; }

            [Required]
            [DataType(DataType.Date)]
            [Display(Name = "Pay Period Start")]
            public DateTime PayPeriodStart { get; set; }

            [Required]
            [DataType(DataType.Date)]
            [Display(Name = "Pay Period End")]
            public DateTime PayPeriodEnd { get; set; }

            [Required]
            [DataType(DataType.Date)]
            [Display(Name = "Pay Date")]
            public DateTime PayDate { get; set; }

            [Display(Name = "Include All Active Employees")]
            public bool IncludeAllActiveEmployees { get; set; } = true;

            public CreatePayrollRunViewModel()
            {
                // Set default values for bi-weekly pay period
                var today = DateTime.Today;
                var startOfWeek = today.AddDays(-(int)today.DayOfWeek);
                PayPeriodStart = startOfWeek.AddDays(-13); // Two weeks ago
                PayPeriodEnd = startOfWeek.AddDays(-1); // End of last week
                PayDate = today.AddDays(7); // Next week
                Description = $"Payroll Run - {PayPeriodStart:MM/dd/yyyy} to {PayPeriodEnd:MM/dd/yyyy}";
            }
        }
    }
}