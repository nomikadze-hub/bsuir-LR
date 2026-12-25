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
            await httpClient.PutAsJsonAsync(id.ToString(), employee);

            if (formFile != null)
            {
                var baseUri = httpClient.BaseAddress!.AbsoluteUri.TrimEnd('/');
                var request = new HttpRequestMessage
                {
                    Method = HttpMethod.Post,
                    RequestUri = new Uri($"{baseUri}/{id}")
                };

                var content = new MultipartFormDataContent();
                var streamContent = new StreamContent(formFile.OpenReadStream());
                content.Add(streamContent, "image", formFile.FileName);
                request.Content = content;

                await httpClient.SendAsync(request);
            }
        }

        public async Task DeleteEmployeeAsync(int id)
        {
            await httpClient.DeleteAsync(id.ToString());
        }

        public async Task<ResponseData<Employee>> CreateEmployeeAsync(Employee employee, IFormFile? formFile)
        {
            // 1. Отправляем объект
            var response = await httpClient.PostAsJsonAsync(httpClient.BaseAddress, employee);
            if (!response.IsSuccessStatusCode)
                return ResponseData<Employee>.Error($"Не удалось создать объект: {response.StatusCode}");

            // 2. Читаем созданный объект (API возвращает ResponseData<Employee>)
            var created = await response.Content.ReadFromJsonAsync<ResponseData<Employee>>();
            if (created == null || created.Data == null)
                return ResponseData<Employee>.Error("Ошибка чтения ответа API");

            // 3. Если есть файл — отправляем его отдельным multipart-запросом к /api/employees/{id}
            if (formFile != null)
            {
                var baseUri = httpClient.BaseAddress!.AbsoluteUri.TrimEnd('/');
                var request = new HttpRequestMessage
                {
                    Method = HttpMethod.Post,
                    RequestUri = new Uri($"{baseUri}/{created.Data.Id}")
                };

                var content = new MultipartFormDataContent();
                var streamContent = new StreamContent(formFile.OpenReadStream());
                content.Add(streamContent, "image", formFile.FileName);
                request.Content = content;

                var imageResponse = await httpClient.SendAsync(request);
                if (!imageResponse.IsSuccessStatusCode)
                    return ResponseData<Employee>.Error($"Не удалось сохранить изображение: {imageResponse.StatusCode}");
            }

            return created;
        }
    }
}