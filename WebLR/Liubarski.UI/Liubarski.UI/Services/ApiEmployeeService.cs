using Liubarski.Domain.Entities;
using Liubarski.Domain.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.WebUtilities;
using System.Net.Http.Json;

namespace Liubarski.UI.Services
{
    public class ApiEmployeeService(HttpClient httpClient) : IEmployeeService
    {
        public async Task<ResponseData<List<Employee>>> GetEmployeeListAsync(string? category)
        {
            var query = new Dictionary<string, string?>();
            if (!string.IsNullOrEmpty(category))
                query["category"] = category;

            var uri = QueryHelpers.AddQueryString(httpClient.BaseAddress!.ToString(), query);

            var result = await httpClient.GetAsync(uri);
            if (result.IsSuccessStatusCode)
            {
                return await result.Content.ReadFromJsonAsync<ResponseData<List<Employee>>>()
                       ?? ResponseData<List<Employee>>.Error("Ошибка чтения API");
            }
            return ResponseData<List<Employee>>.Error("Ошибка чтения API");
        }

        public async Task<ResponseData<Employee>> GetEmployeeByIdAsync(int id)
        {
            var result = await httpClient.GetAsync(id.ToString());
            if (result.IsSuccessStatusCode)
            {
                return await result.Content.ReadFromJsonAsync<ResponseData<Employee>>()
                       ?? ResponseData<Employee>.Error("Ошибка чтения API");
            }
            return ResponseData<Employee>.Error("Ошибка чтения API");
        }

        public async Task UpdateEmployeeAsync(int id, Employee employee, IFormFile? formFile)
        {
            var response = await httpClient.PutAsJsonAsync(id.ToString(), employee);
            // загрузка файла — в блоке 5
        }

        public async Task DeleteEmployeeAsync(int id)
        {
            await httpClient.DeleteAsync(id.ToString());
        }

        public async Task<ResponseData<Employee>> CreateEmployeeAsync(Employee employee, IFormFile? formFile)
        {
            var response = await httpClient.PostAsJsonAsync(httpClient.BaseAddress, employee);
            if (!response.IsSuccessStatusCode)
                return ResponseData<Employee>.Error($"Не удалось создать объект: {response.StatusCode}");

            var created = await response.Content.ReadFromJsonAsync<ResponseData<Employee>>();
            // загрузка файла — в блоке 5
            return created ?? ResponseData<Employee>.Error("Ошибка чтения API");
        }
    }
}