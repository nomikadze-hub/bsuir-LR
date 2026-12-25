using Liubarski.Domain.Entities;
using Liubarski.Domain.Models;
using System.Net.Http.Json;

namespace Liubarski.Blazor.Services
{
    public class ApiProductService(HttpClient httpClient) : IProductService<Employee>
    {
        private List<Employee> _employees = new();
        private int _currentPage = 1;
        private int _totalPages = 1;

        public IEnumerable<Employee> Products => _employees;
        public int CurrentPage => _currentPage;
        public int TotalPages => _totalPages;

        public event Action? ListChanged;

        public async Task GetProducts(int pageNo = 1, int pageSize = 3)
        {
            var result = await httpClient.GetAsync(httpClient.BaseAddress);
            if (result.IsSuccessStatusCode)
            {
                var responseData = await result.Content
                    .ReadFromJsonAsync<ResponseData<List<Employee>>>();

                if (responseData?.Data == null || responseData.Data.Count == 0)
                {
                    _employees = new();
                    _currentPage = 1;
                    _totalPages = 0;
                    ListChanged?.Invoke();
                    return;
                }

                _currentPage = pageNo;
                _totalPages = (int)Math.Ceiling(responseData.Data.Count / (double)pageSize);

                _employees = responseData.Data
                    .Skip((pageNo - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                ListChanged?.Invoke();
            }
            else
            {
                _employees = new();
                _currentPage = 1;
                _totalPages = 0;
                ListChanged?.Invoke();
            }
        }
    }
}