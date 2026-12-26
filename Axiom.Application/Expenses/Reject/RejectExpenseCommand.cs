namespace Axiom.Application.Expenses.Reject;

public record RejectExpenseCommand(
    Guid ExpenseId);
