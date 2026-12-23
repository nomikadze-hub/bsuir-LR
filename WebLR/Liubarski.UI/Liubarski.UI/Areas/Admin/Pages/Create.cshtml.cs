using Liubarski.Domain.Entities;
using Liubarski.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;

namespace Liubarski.UI.Areas.Admin.Pages
{
    [Authorize(Policy = "admin")]
    public class CreateModel : PageModel
    {
        private readonly IEmployeeService _employeeService;
        private readonly IDutyService _dutyService;

        public CreateModel(IEmployeeService employeeService, IDutyService dutyService)
        {
            _employeeService = employeeService;
            _dutyService = dutyService;
        }

        [BindProperty]
        public Employee Employee { get; set; } = new();

        public List<SelectListItem> Duties { get; set; } = new();

        public async Task OnGetAsync()
        {
            await FillDutiesAsync();
        }

        public async Task<IActionResult> OnPostAsync(IFormFile? formFile)
        {
            await FillDutiesAsync();

            if (formFile != null)
            {
                // Проверка расширения
                var ext = Path.GetExtension(formFile.FileName).ToLower();
                if (ext is not (".jpg" or ".jpeg" or ".png" or ".gif" or ".webp"))
                {
                    ModelState.AddModelError("formFile", "Недопустимый формат файла");
                    return Page();
                }
            }

            var response = await _employeeService.CreateEmployeeAsync(Employee, formFile);
            if (!response.Success)
            {
                ModelState.AddModelError("", response.ErrorMessage ?? "Ошибка создания");
                return Page();
            }

            return RedirectToPage("./Index");
        }

        private async Task FillDutiesAsync()
        {
            var response = await _dutyService.GetDutyListAsync();
            if (response.Success && response.Data != null)
            {
                Duties = response.Data
                    .Select(d => new SelectListItem(d.Name, d.Id.ToString()))
                    .ToList();
            }
        }
    }
}