using System;

namespace ShiftMgmt.DTOs
{
    public record ShiftCreateDto(int EmployeeId, DateTime Start, DateTime End);
    public record ShiftUpdateDto(DateTime Start, DateTime End);
    public record ShiftReadDto(int Id, int EmployeeId, DateTime Start, DateTime End);
}
