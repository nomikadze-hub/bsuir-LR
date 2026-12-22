using Liubarski.Domain.Entities;
using Liubarski.Domain.Models;

namespace Liubarski.UI.Services
{
    public class MemoryDutyService : IDutyService
    {
        public Task<ResponseData<List<Duty>>> GetDutyListAsync()
        {
            var duties = new List<Duty>
            {
                new Duty { Id = 1, Name = "Менеджер", NormalizedName = "manager", Importance = 8 },
                new Duty { Id = 2, Name = "Водитель", NormalizedName = "driver", Importance = 6 },
                new Duty { Id = 3, Name = "Бухгалтер", NormalizedName = "accountant", Importance = 9 },
                new Duty { Id = 4, Name = "Разработчик", NormalizedName = "developer", Importance = 10 }
            };

            return Task.FromResult(ResponseData<List<Duty>>.OK(duties));
        }
    }
}