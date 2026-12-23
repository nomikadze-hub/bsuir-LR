using Liubarski.Domain.Entities;
using Liubarski.UI.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;

namespace Liubarski.UI.Areas.Admin.Pages
{
    [Authorize(Policy = "admin")]
    public class IndexModel : PageModel
    {
        private readonly IEmployeeService _employeeService;

        public IndexModel(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        public List<Employee> Employees { get; set; } = new();

        public async Task OnGetAsync()
        {
            var response = await _employeeService.GetEmployeeListAsync(null);
            if (response.Success && response.Data != null)
                Employees = response.Data;
        }
    }
}