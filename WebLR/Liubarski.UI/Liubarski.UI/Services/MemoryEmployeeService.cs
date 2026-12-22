using Liubarski.Domain.Entities;
using Liubarski.Domain.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace Liubarski.UI.Services
{
    public class MemoryEmployeeService : IEmployeeService
    {
        private readonly List<Employee> _employees;
        private readonly List<Duty> _duties;
        private readonly IWebHostEnvironment _env;

        public MemoryEmployeeService(IDutyService dutyService, IWebHostEnvironment env)
        {
            _env = env;
            _duties = dutyService.GetDutyListAsync().Result.Data!;
            _employees = new List<Employee>();
            SetupData();
        }

        private void SetupData()
        {
            _employees.AddRange(new List<Employee>
            {
                new Employee { Id = 1, Name = "Иванов Иван", Description = "Старший менеджер",
                    Salary = 80000, Image = "Images/employee1.jpg",
                    DutyId = _duties.Find(d => d.NormalizedName == "manager")!.Id },
                new Employee { Id = 2, Name = "Петров Пётр", Description = "Водитель категории B",
                    Salary = 60000, Image = "Images/employee2.jpg",
                    DutyId = _duties.Find(d => d.NormalizedName == "driver")!.Id },
                new Employee { Id = 3, Name = "Сидорова Анна", Description = "Главный бухгалтер",
                    Salary = 90000, Image = "Images/employee3.jpg",
                    DutyId = _duties.Find(d => d.NormalizedName == "accountant")!.Id },
                new Employee { Id = 4, Name = "Кузнецов Алексей", Description = "Ведущий разработчик",
                    Salary = 120000, Image = "Images/employee4.jpg",
                    DutyId = _duties.Find(d => d.NormalizedName == "developer")!.Id },
                new Employee { Id = 5, Name = "Смирнов Дмитрий", Description = "Менеджер по продажам",
                    Salary = 70000, Image = "Images/employee5.jpg",
                    DutyId = _duties.Find(d => d.NormalizedName == "manager")!.Id }
            });
        }

        public Task<ResponseData<List<Employee>>> GetEmployeeListAsync(string? category)
        {
            int? dutyId = null;
            if (category != null)
                dutyId = _duties.Find(d => d.NormalizedName.Equals(category))?.Id;

            var data = _employees
                .Where(e => dutyId == null || e.DutyId.Equals(dutyId))
                .ToList();

            if (data.Count == 0)
                return Task.FromResult(ResponseData<List<Employee>>.Error("Нет сотрудников в выбранной категории"));

            foreach (var e in data)
                e.Duty = _duties.Find(d => d.Id == e.DutyId);

            return Task.FromResult(ResponseData<List<Employee>>.OK(data));
        }

        public Task<ResponseData<Employee>> GetEmployeeByIdAsync(int id)
        {
            var employee = _employees.Find(e => e.Id == id);
            if (employee == null)
                return Task.FromResult(ResponseData<Employee>.Error("Сотрудник не найден"));

            employee.Duty = _duties.Find(d => d.Id == employee.DutyId);
            return Task.FromResult(ResponseData<Employee>.OK(employee));
        }

        public async Task<ResponseData<Employee>> CreateEmployeeAsync(Employee employee, IFormFile? formFile)
        {
            employee.Id = _employees.Count == 0 ? 1 : _employees.Max(e => e.Id) + 1;

            if (formFile != null)
                employee.Image = await SaveFileAsync(formFile);

            _employees.Add(employee);
            return ResponseData<Employee>.OK(employee);
        }

        public async Task UpdateEmployeeAsync(int id, Employee employee, IFormFile? formFile)
        {
            var existing = _employees.Find(e => e.Id == id);
            if (existing == null) return;

            existing.Name = employee.Name;
            existing.Description = employee.Description;
            existing.Salary = employee.Salary;
            existing.DutyId = employee.DutyId;

            if (formFile != null)
                existing.Image = await SaveFileAsync(formFile);
            else if (!string.IsNullOrEmpty(employee.Image))
                existing.Image = employee.Image;
        }

        public Task DeleteEmployeeAsync(int id)
        {
            _employees.RemoveAll(e => e.Id == id);
            return Task.CompletedTask;
        }

        private async Task<string> SaveFileAsync(IFormFile file)
        {
            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
            var path = Path.Combine(_env.WebRootPath, "Images", fileName);

            using var stream = new FileStream(path, FileMode.Create);
            await file.CopyToAsync(stream);

            return "Images/" + fileName;
        }
    }
}