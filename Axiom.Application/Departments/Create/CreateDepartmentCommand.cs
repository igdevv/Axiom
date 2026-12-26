namespace Axiom.Application.Departments.Create;

public record CreateDepartmentCommand(
    string Name,
    decimal MonthlyBudget);
