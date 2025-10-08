using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShiftMgmt.Data;
using ShiftMgmt.DTOs;
using ShiftMgmt.Services;

namespace ShiftMgmt.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ShiftsController : ControllerBase
    {
        private readonly IShiftService _svc;
        private readonly AppDbContext _db;
        public ShiftsController(IShiftService svc, AppDbContext db) { _svc = svc; _db = db; }

        [HttpPost]
        public async Task<IActionResult> CreateShift(ShiftCreateDto dto)
        {
            try
            {
                var shift = await _svc.CreateShiftAsync(dto);
                return CreatedAtAction(nameof(GetShift), new { id = shift.Id }, shift);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetShift(int id)
        {
            var shift = await _db.Shifts.IgnoreQueryFilters().FirstOrDefaultAsync(s => s.Id == id);
            if (shift == null) return NotFound();
            return Ok(shift);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateShift(int id, ShiftUpdateDto dto)
        {
            try
            {
                await _svc.UpdateShiftAsync(id, dto);
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteShift(int id)
        {
            try
            {
                await _svc.SoftDeleteShiftAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpGet]
        public async Task<IActionResult> List([FromQuery] DateTime? from, [FromQuery] DateTime? to)
        {
            var q = _db.Shifts.AsQueryable();
            if (from.HasValue) q = q.Where(s => s.End > from.Value.ToUniversalTime());
            if (to.HasValue) q = q.Where(s => s.Start < to.Value.ToUniversalTime());
            var items = await q.OrderByDescending(s => s.Start).ToListAsync();
            return Ok(items);
        }
    }
}
