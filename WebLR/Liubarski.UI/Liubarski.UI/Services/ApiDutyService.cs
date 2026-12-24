using Liubarski.Domain.Entities;
using Liubarski.Domain.Models;
using System.Net.Http.Json;

namespace Liubarski.UI.Services
{
    public class ApiDutyService(HttpClient httpClient) : IDutyService
    {
        public async Task<ResponseData<List<Duty>>> GetDutyListAsync()
        {
            var result = await httpClient.GetAsync(httpClient.BaseAddress);
            if (result.IsSuccessStatusCode)
            {
                return await result.Content.ReadFromJsonAsync<ResponseData<List<Duty>>>()
                       ?? ResponseData<List<Duty>>.Error("Ошибка чтения API");
            }
            return ResponseData<List<Duty>>.Error("Ошибка чтения API");
        }
    }
}