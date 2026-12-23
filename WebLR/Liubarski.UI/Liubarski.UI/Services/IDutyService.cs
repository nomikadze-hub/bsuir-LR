using Liubarski.Domain.Entities;
using Liubarski.Domain.Models;

namespace Liubarski.UI.Services
{
    public interface IDutyService
    {
        // Получение списка всех должностных обязанностей (категорий)
        Task<ResponseData<List<Duty>>> GetDutyListAsync();
    }
}