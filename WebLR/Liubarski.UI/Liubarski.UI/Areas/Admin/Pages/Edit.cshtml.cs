using Liubarski.Domain.Entities;
using Liubarski.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;

namespace Liubarski.UI.Areas.Admin.Pages
{
    [Authorize(Policy = "admin")]
    public class EditModel : PageModel
    {
        private readonly IEmployeeService _employeeService;
        private readonly IDutyService _dutyService;

        public EditModel(IEmployeeService employeeService, IDutyService dutyService)
        {
            _employeeService = employeeService;
            _dutyService = dutyService;
        }

        [BindProperty]
        public Employee Employee { get; set; } = new();

        public List<SelectListItem> Duties { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null) return NotFound();

            var response = await _employeeService.GetEmployeeByIdAsync(id.Value);
            if (!response.Success || response.Data == null) return NotFound();

            Employee = response.Data;
            await FillDutiesAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(IFormFile? formFile)
        {
            await FillDutiesAsync();

            if (formFile != null)
            {
                var ext = Path.GetExtension(formFile.FileName).ToLower();
                if (ext is not (".jpg" or ".jpeg" or ".png" or ".gif" or ".webp"))
                {
                    ModelState.AddModelError("formFile", "Недопустимый формат файла");
                    return Page();
                }
            }

            // Если новое изображение не загружено, а поле Image не заполнено на форме —
            // нужно сохранить старое.... загружаем текущее состояние и переносим Image.                всё.
            var current = await _employeeService.GetEmployeeByIdAsync(Employee.Id);
            if (current.Success && current.Data != null && formFile == null)
                Employee.Image = current.Data.Image;

            await _employeeService.UpdateEmployeeAsync(Employee.Id, Employee, formFile);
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