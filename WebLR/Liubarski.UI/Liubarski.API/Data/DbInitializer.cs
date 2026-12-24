using Liubarski.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Liubarski.API.Data
{
    public static class DbInitializer
    {
        public static async Task SeedData(WebApplication app)
        {
            // Адрес API (порт из launchSettings)
            var uri = "https://localhost:7002/";

            using var scope = app.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            // Выполнить миграции (если ещё не применялись)
            await context.Database.MigrateAsync();

            // Если категорий ещё нет — заполняем
            if (!context.Duties.Any() && !context.Employees.Any())
            {
                var duties = new Duty[]
                {
                    new Duty { Name = "Менеджер", NormalizedName = "manager", Importance = 8 },
                    new Duty { Name = "Водитель", NormalizedName = "driver", Importance = 6 },
                    new Duty { Name = "Бухгалтер", NormalizedName = "accountant", Importance = 9 },
                    new Duty { Name = "Разработчик", NormalizedName = "developer", Importance = 10 }
                };

                await context.Duties.AddRangeAsync(duties);
                await context.SaveChangesAsync();

                var employees = new List<Employee>
                {
                    new Employee
                    {
                        Name = "Иванов Иван",
                        Description = "Старший менеджер",
                        Salary = 80000,
                        Image = uri + "Images/employee1.jpg",
                        Duty = duties.FirstOrDefault(d => d.NormalizedName == "manager")
                    },
                    new Employee
                    {
                        Name = "Петров Пётр",
                        Description = "Водитель категории B",
                        Salary = 60000,
                        Image = uri + "Images/employee2.jpg",
                        Duty = duties.FirstOrDefault(d => d.NormalizedName == "driver")
                    },
                    new Employee
                    {
                        Name = "Сидорова Анна",
                        Description = "Главный бухгалтер",
                        Salary = 90000,
                        Image = uri + "Images/employee3.jpg",
                        Duty = duties.FirstOrDefault(d => d.NormalizedName == "accountant")
                    },
                    new Employee
                    {
                        Name = "Кузнецов Алексей",
                        Description = "Ведущий разработчик",
                        Salary = 120000,
                        Image = uri + "Images/employee4.jpg",
                        Duty = duties.FirstOrDefault(d => d.NormalizedName == "developer")
                    },
                    new Employee
                    {
                        Name = "Смирнов Дмитрий",
                        Description = "Менеджер по продажам",
                        Salary = 70000,
                        Image = uri + "Images/employee5.jpg",
                        Duty = duties.FirstOrDefault(d => d.NormalizedName == "manager")
                    }
                };

                await context.Employees.AddRangeAsync(employees);
                await context.SaveChangesAsync();
            }
        }
    }
}