using Microsoft.AspNetCore.Mvc;
using ShiftMgmt.Services;

namespace ShiftMgmt.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportsController : ControllerBase
    {
        private readonly IShiftService _svc;
        public ReportsController(IShiftService svc) => _svc = svc;

        [HttpGet("total-hours/{employeeId}")]
        public async Task<IActionResult> GetTotalHours(int employeeId, [FromQuery] DateTime from, [FromQuery] DateTime to)
        {
            var hours = await _svc.GetTotalHoursAsync(employeeId, from, to);
            return Ok(new { EmployeeId = employeeId, TotalHours = hours });
        }

        [HttpGet("top-employee/{year}/{month}")]
        public async Task<IActionResult> TopEmployee(int year, int month)
        {
            var (employee, hours) = await _svc.GetEmployeeWithMostHoursAsync(year, month);
            if (employee == null) return NotFound(new { message = "No shifts found for this month" });
            return Ok(new { Employee = employee, Hours = hours });
        }

        [HttpGet("average-hours")]
        public async Task<IActionResult> Average([FromQuery] DateTime from, [FromQuery] DateTime to)
        {
            var avg = await _svc.GetAverageWorkingHoursAsync(from, to);
            return Ok(new { From = from, To = to, AverageHoursPerEmployee = avg });
        }
    }
}
