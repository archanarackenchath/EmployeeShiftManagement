using Microsoft.EntityFrameworkCore;
using ShiftMgmt.Data;
using ShiftMgmt.DTOs;
using ShiftMgmt.Models;

namespace ShiftMgmt.Services
{
    public class ShiftService : IShiftService
    {
        private readonly AppDbContext _db;
        public ShiftService(AppDbContext db) => _db = db;

        public async Task<Shift> CreateShiftAsync(ShiftCreateDto dto)
        {
            if (dto.End <= dto.Start)
                throw new ArgumentException("Shift End must be after Start");

            var emp = await _db.Employees.FindAsync(dto.EmployeeId);
            if (emp == null || !emp.IsActive)
                throw new InvalidOperationException("Employee not found or inactive");

            var startUtc = dto.Start.ToUniversalTime();
            var endUtc = dto.End.ToUniversalTime();

            bool overlap = await _db.Shifts
                .Where(s => s.EmployeeId == dto.EmployeeId && !s.IsDeleted)
                .AnyAsync(s => startUtc < s.End && s.Start < endUtc);

            if (overlap)
                throw new InvalidOperationException("Overlapping shift exists for the employee");

            var shift = new Shift
            {
                EmployeeId = dto.EmployeeId,
                Start = startUtc,
                End = endUtc,
                IsDeleted = false,
                CreatedAt = DateTime.UtcNow
            };

            _db.Shifts.Add(shift);
            await _db.SaveChangesAsync();
            return shift;
        }

        public async Task UpdateShiftAsync(int shiftId, ShiftUpdateDto dto)
        {
            if (dto.End <= dto.Start)
                throw new ArgumentException("Shift End must be after Start");

            var shift = await _db.Shifts.IgnoreQueryFilters().FirstOrDefaultAsync(s => s.Id == shiftId && !s.IsDeleted);
            if (shift == null) throw new KeyNotFoundException("Shift not found");

            var startUtc = dto.Start.ToUniversalTime();
            var endUtc = dto.End.ToUniversalTime();

            bool overlap = await _db.Shifts
                .Where(s => s.EmployeeId == shift.EmployeeId && s.Id != shiftId && !s.IsDeleted)
                .AnyAsync(s => startUtc < s.End && s.Start < endUtc);

            if (overlap)
                throw new InvalidOperationException("Updated shift overlaps with existing shift");

            shift.Start = startUtc;
            shift.End = endUtc;
            await _db.SaveChangesAsync();
        }

        public async Task SoftDeleteShiftAsync(int shiftId)
        {
            var shift = await _db.Shifts.IgnoreQueryFilters().FirstOrDefaultAsync(s => s.Id == shiftId);
            if (shift == null) throw new KeyNotFoundException("Shift not found");

            shift.IsDeleted = true;
            await _db.SaveChangesAsync();
        }

        public async Task<double> GetTotalHoursAsync(int employeeId, DateTime from, DateTime to)
        {
            var fromUtc = from.ToUniversalTime();
            var toUtc = to.ToUniversalTime();

            var shifts = await _db.Shifts
                .Where(s => s.EmployeeId == employeeId && !s.IsDeleted && s.Start < toUtc && s.End > fromUtc)
                .ToListAsync();

            double totalHours = 0;
            foreach (var s in shifts)
            {
                var actualStart = s.Start < fromUtc ? fromUtc : s.Start;
                var actualEnd = s.End > toUtc ? toUtc : s.End;
                totalHours += (actualEnd - actualStart).TotalHours;
            }

            return totalHours;
        }

        public async Task<(Models.Employee? Employee, double Hours)> GetEmployeeWithMostHoursAsync(int year, int month)
        {
            var monthStart = new DateTime(year, month, 1, 0, 0, 0, DateTimeKind.Utc);
            var monthEnd = monthStart.AddMonths(1);

            var shifts = await _db.Shifts
                .Where(s => !s.IsDeleted && s.Start < monthEnd && s.End > monthStart)
                .ToListAsync();

            var grouped = shifts
                .GroupBy(s => s.EmployeeId)
                .Select(g => new
                {
                    EmployeeId = g.Key,
                    Hours = g.Sum(s =>
                    {
                        var sStart = s.Start < monthStart ? monthStart : s.Start;
                        var sEnd = s.End > monthEnd ? monthEnd : s.End;
                        return (sEnd - sStart).TotalHours;
                    })
                })
                .OrderByDescending(x => x.Hours)
                .FirstOrDefault();

            if (grouped == null) return (null, 0);
            var employee = await _db.Employees.FindAsync(grouped.EmployeeId);
            return (employee, grouped.Hours);
        }

        public async Task<double> GetAverageWorkingHoursAsync(DateTime from, DateTime to)
        {
            var fromUtc = from.ToUniversalTime();
            var toUtc = to.ToUniversalTime();

            var shifts = await _db.Shifts
                .Where(s => !s.IsDeleted && s.Start < toUtc && s.End > fromUtc)
                .ToListAsync();

            var perEmployeeHours = shifts
                .GroupBy(s => s.EmployeeId)
                .Select(g => g.Sum(s =>
                {
                    var sStart = s.Start < fromUtc ? fromUtc : s.Start;
                    var sEnd = s.End > toUtc ? toUtc : s.End;
                    return (sEnd - sStart).TotalHours;
                }))
                .ToList();

            if (!perEmployeeHours.Any()) return 0;
            return perEmployeeHours.Average();
        }
    }
}
