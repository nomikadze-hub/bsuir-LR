using Liubarski.API.Data;
using Liubarski.Domain.Entities;
using Liubarski.Domain.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Liubarski.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public EmployeesController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // GET: api/Employees?category=manager
        [HttpGet]
        public async Task<ActionResult<ResponseData<List<Employee>>>> GetEmployees(string? category)
        {
            var data = await _context.Employees
                .Include(e => e.Duty)
                .Where(e => string.IsNullOrEmpty(category)
                    || e.Duty!.NormalizedName.Equals(category))
                .ToListAsync();

            if (data.Count == 0)
            {
                return ResponseData<List<Employee>>.Error("Нет объектов в выбранной категории");
            }

            return ResponseData<List<Employee>>.OK(data);
        }

        // GET: api/Employees/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ResponseData<Employee>>> GetEmployee(int id)
        {
            var employee = await _context.Employees
                .Include(e => e.Duty)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (employee == null)
            {
                return ResponseData<Employee>.Error("Сотрудник не найден");
            }

            return ResponseData<Employee>.OK(employee);
        }

        // PUT: api/Employees/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutEmployee(int id, Employee employee)
        {
            if (id != employee.Id)
            {
                return BadRequest();
            }

            _context.Entry(employee).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await EmployeeExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/Employees
        [HttpPost]
        public async Task<ActionResult<ResponseData<Employee>>> PostEmployee(Employee employee)
        {
            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetEmployee), new { id = employee.Id },
                ResponseData<Employee>.OK(employee));
        }

        // POST: api/Employees/5  (сохранение изображения)
        [HttpPost("{id}")]
        public async Task<IActionResult> SaveImage(int id, IFormFile image)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null)
            {
                return NotFound();
            }

            var imagesPath = Path.Combine(_env.WebRootPath, "Images");
            var randomName = Path.GetRandomFileName();
            var extension = Path.GetExtension(image.FileName);
            var fileName = Path.ChangeExtension(randomName, extension);
            var filePath = Path.Combine(imagesPath, fileName);

            using var stream = System.IO.File.OpenWrite(filePath);
            await image.CopyToAsync(stream);

            var host = "https://" + Request.Host;
            var url = $"{host}/Images/{fileName}";
            employee.Image = url;
            await _context.SaveChangesAsync();

            return Ok();
        }

        // DELETE: api/Employees/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null)
            {
                return NotFound();
            }

            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private async Task<bool> EmployeeExists(int id)
        {
            return await _context.Employees.AnyAsync(e => e.Id == id);
        }
    }
}