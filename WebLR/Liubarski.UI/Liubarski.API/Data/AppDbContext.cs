using Liubarski.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Liubarski.API.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<Duty> Duties { get; set; }
        public DbSet<Employee> Employees { get; set; }
    }
}