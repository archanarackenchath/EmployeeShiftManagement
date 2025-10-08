using ShiftMgmt.DTOs;
using ShiftMgmt.Models;
using System;
using System.Threading.Tasks;

namespace ShiftMgmt.Services
{
    public interface IShiftService
    {
        Task<Shift> CreateShiftAsync(ShiftCreateDto dto);
        Task UpdateShiftAsync(int shiftId, ShiftUpdateDto dto);
        Task SoftDeleteShiftAsync(int shiftId);
        Task<double> GetTotalHoursAsync(int employeeId, DateTime from, DateTime to);
        Task<(Models.Employee? Employee, double Hours)> GetEmployeeWithMostHoursAsync(int year, int month);
        Task<double> GetAverageWorkingHoursAsync(DateTime from, DateTime to);
    }
}
