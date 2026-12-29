namespace Axiom.Api.Contracts.Employees;

public record CreateEmployeeRequest(string FullName, string Email, Guid DepartmentId);
