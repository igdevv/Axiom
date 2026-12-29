namespace Axiom.Api.Contracts.Expenses;

public record CreateExpenseRequest(Guid EmployeeId,
    string Description,
    decimal Amount);
