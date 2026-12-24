namespace Axiom.Application.Employees.Create;

public record CreateEmployeeCommand(
    string FullName,
    string Email,
    Guid DepartmentId);
