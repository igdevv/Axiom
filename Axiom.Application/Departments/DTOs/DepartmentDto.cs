namespace Axiom.Application.Departments.DTOs;

public record DepartmentDto(
    Guid Id,
    string Name,
    decimal MonthlyBudget,
    decimal UsedBudget,
    decimal AvailableBudget,
    bool IsActive,
    DateTime CreatedAt);
