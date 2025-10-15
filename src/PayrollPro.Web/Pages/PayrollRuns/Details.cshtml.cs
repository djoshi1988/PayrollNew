using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PayrollPro.Payrolls;

namespace PayrollPro.Web.Pages.PayrollRuns
{
    public class DetailsModel : PageModel
    {
        private readonly IPayrollRunAppService _payrollRunAppService;

        public DetailsModel(IPayrollRunAppService payrollRunAppService)
        {
            _payrollRunAppService = payrollRunAppService;
        }

        [BindProperty(SupportsGet = true)]
        public Guid Id { get; set; }

        public PayrollRunDto? PayrollRun { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            try
            {
                PayrollRun = await _payrollRunAppService.GetAsync(Id);
                if (PayrollRun == null)
                {
                    return NotFound();
                }
                return Page();
            }
            catch (Exception)
            {
                return NotFound();
            }
        }

        public async Task<IActionResult> OnPostProcessEmployeesAsync()
        {
            try
            {
                await _payrollRunAppService.ProcessEmployeesAsync(Id);
                return RedirectToPage();
            }
            catch (Exception)
            {
                // Add error handling
                return Page();
            }
        }

        public async Task<IActionResult> OnPostSoftLockAsync()
        {
            try
            {
                await _payrollRunAppService.SoftLockAsync(Id);
                return RedirectToPage();
            }
            catch (Exception)
            {
                // Add error handling
                return Page();
            }
        }

        public async Task<IActionResult> OnPostHardLockAsync()
        {
            try
            {
                await _payrollRunAppService.HardLockAsync(Id);
                return RedirectToPage();
            }
            catch (Exception)
            {
                // Add error handling
                return Page();
            }
        }

        public async Task<IActionResult> OnPostSubmitForApprovalAsync()
        {
            try
            {
                await _payrollRunAppService.SubmitForApprovalAsync(Id);
                return RedirectToPage();
            }
            catch (Exception)
            {
                // Add error handling
                return Page();
            }
        }

        public async Task<IActionResult> OnPostFinalizeAsync()
        {
            try
            {
                await _payrollRunAppService.FinalizeAsync(Id);
                return RedirectToPage();
            }
            catch (Exception)
            {
                // Add error handling
                return Page();
            }
        }

        public async Task<IActionResult> OnPostCreateDisbursementAsync()
        {
            try
            {
                await _payrollRunAppService.CreateDisbursementAsync(Id);
                return RedirectToPage();
            }
            catch (Exception)
            {
                // Add error handling
                return Page();
            }
        }
    }
}