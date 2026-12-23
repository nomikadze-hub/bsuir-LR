using Liubarski.Domain.Entities;
using Liubarski.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;

namespace Liubarski.UI.Areas.Admin.Pages
{
    [Authorize(Policy = "admin")]
    public class DeleteModel : PageModel
    {
        private readonly IEmployeeService _employeeService;

        public DeleteModel(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        [BindProperty]
        public Employee Employee { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null) return NotFound();

            var response = await _employeeService.GetEmployeeByIdAsync(id.Value);
            if (!response.Success || response.Data == null) return NotFound();

            Employee = response.Data;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null) return NotFound();

            await _employeeService.DeleteEmployeeAsync(id.Value);
            return RedirectToPage("./Index");
        }
    }
}