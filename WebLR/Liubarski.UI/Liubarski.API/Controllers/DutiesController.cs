using Liubarski.API.Data;
using Liubarski.Domain.Entities;
using Liubarski.Domain.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Liubarski.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DutiesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DutiesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Duties
        [HttpGet]
        public async Task<ActionResult<ResponseData<IEnumerable<Duty>>>> GetDuties()
        {
            var response = new ResponseData<IEnumerable<Duty>>
            {
                Data = await _context.Duties.ToListAsync()
            };
            return response;
        }
    }
}