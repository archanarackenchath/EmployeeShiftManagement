using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShiftMgmt.Data;
using ShiftMgmt.DTOs;
using ShiftMgmt.Models;

namespace ShiftMgmt.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeesController : ControllerBase
    {
        private readonly AppDbContext _db;
        public EmployeesController(AppDbContext db) => _db = db;

        [HttpPost]
        public async Task<IActionResult> Create(EmployeeCreateDto dto)
        {
            if (await _db.Employees.AnyAsync(e => e.Email == dto.Email))
                return BadRequest(new { message = "Email already in use" });

            var emp = new Employee
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email
            };
            _db.Employees.Add(emp);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = emp.Id }, emp);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var emp = await _db.Employees.FindAsync(id);
            if (emp == null) return NotFound();
            return Ok(emp);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, EmployeeUpdateDto dto)
        {
            var emp = await _db.Employees.FindAsync(id);
            if (emp == null) return NotFound();

            if (!string.IsNullOrWhiteSpace(dto.Email) && dto.Email != emp.Email)
            {
                if (await _db.Employees.AnyAsync(e => e.Email == dto.Email && e.Id != id))
                    return BadRequest(new { message = "Email already used by another employee" });
                emp.Email = dto.Email;
            }
            if (!string.IsNullOrWhiteSpace(dto.FirstName)) emp.FirstName = dto.FirstName;
            if (!string.IsNullOrWhiteSpace(dto.LastName)) emp.LastName = dto.LastName;
            if (dto.IsActive.HasValue) emp.IsActive = dto.IsActive.Value;

            await _db.SaveChangesAsync();
            return NoContent();
        }

        [HttpGet("active")]
        public async Task<IActionResult> GetActive([FromQuery] int page = 1)
        {
            const int pageSize = 10;
            if (page < 1) page = 1;
            var query = _db.Employees.Where(e => e.IsActive).OrderBy(e => e.Id);
            var total = await query.CountAsync();
            var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
            return Ok(new { Page = page, PageSize = pageSize, Total = total, Items = items });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Deactivate(int id)
        {
            var emp = await _db.Employees.FindAsync(id);
            if (emp == null) return NotFound();
            emp.IsActive = false;
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
