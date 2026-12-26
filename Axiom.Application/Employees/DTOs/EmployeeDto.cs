namespace Axiom.Application.Employees.DTOs;

public record EmployeeDto(
    Guid Id,
    string FullName,
    string Email,
    Guid DepartmentId,
    bool IsActive,
    DateTime CreatedAt);
