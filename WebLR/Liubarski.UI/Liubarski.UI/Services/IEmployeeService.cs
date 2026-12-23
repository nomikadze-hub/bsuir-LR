using Liubarski.Domain.Entities;
using Liubarski.Domain.Models;
using Microsoft.AspNetCore.Http;

namespace Liubarski.UI.Services
{
    public interface IEmployeeService
    {
        // Получение списка всех сотрудников (с фильтрацией по категории)
        Task<ResponseData<List<Employee>>> GetEmployeeListAsync(string? category);

        // Поиск сотрудника по Id
        Task<ResponseData<Employee>> GetEmployeeByIdAsync(int id);

        // Обновление сотрудника
        Task UpdateEmployeeAsync(int id, Employee employee, IFormFile? formFile);

        // Удаление сотрудника
        Task DeleteEmployeeAsync(int id);

        // Создание сотрудника
        Task<ResponseData<Employee>> CreateEmployeeAsync(Employee employee, IFormFile? formFile);
    }
}