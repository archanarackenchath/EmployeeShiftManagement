namespace ShiftMgmt.DTOs
{
    public record EmployeeCreateDto(string FirstName, string LastName, string Email);
    public record EmployeeUpdateDto(string? FirstName, string? LastName, string? Email, bool? IsActive);
    public record EmployeeReadDto(int Id, string FirstName, string LastName, string Email, bool IsActive);
}
