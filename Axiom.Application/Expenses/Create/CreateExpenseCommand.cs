namespace Axiom.Application.Expenses.Create;

public record CreateExpenseCommand(
    Guid EmployeeId,
    string Description,
    decimal Amount);
