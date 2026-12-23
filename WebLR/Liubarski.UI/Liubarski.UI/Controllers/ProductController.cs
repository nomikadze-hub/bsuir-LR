using Liubarski.Domain.Entities;
using Liubarski.UI.Services;
using Microsoft.AspNetCore.Mvc;

namespace Liubarski.UI.Controllers
{
    public class ProductController : Controller
    {
        private readonly IDutyService _dutyService;
        private readonly IEmployeeService _employeeService;

        public ProductController(IDutyService dutyService, IEmployeeService employeeService)
        {
            _dutyService = dutyService;
            _employeeService = employeeService;
        }

        public async Task<IActionResult> Index(string? category)
        {
            // 1. Список категорий
            var dutiesResponse = await _dutyService.GetDutyListAsync();
            if (!dutiesResponse.Success)
                return NotFound(dutiesResponse.ErrorMessage);
            ViewData["duties"] = dutiesResponse.Data;

            // 2. Имя текущей категории (или "Все")
            var currentDuty = category == null
                ? "Все"
                : dutiesResponse.Data!.FirstOrDefault(d => d.NormalizedName == category)?.Name ?? "Все";
            ViewData["currentDuty"] = currentDuty;

            // 3. Список сотрудников с фильтрацией
            var employeeResponse = await _employeeService.GetEmployeeListAsync(category);
            if (!employeeResponse.Success)
                ViewData["Error"] = employeeResponse.ErrorMessage;

            return View(employeeResponse.Data);
        }
    }
}