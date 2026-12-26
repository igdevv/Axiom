using Axiom.Application.Expenses.DTOs;
using Axiom.Application.Interfaces;

namespace Axiom.Application.Expenses.GetById;

public class GetExpenseByIdHandler
{
    private readonly IExpenseRepository _expenseRepository;

    public GetExpenseByIdHandler(IExpenseRepository expenseRepository)
    {
        _expenseRepository = expenseRepository;
    }

    public async Task<ExpenseDto?> HandleAsync(GetExpenseByIdQuery query, CancellationToken cancellationToken)
    {
        var expense = await _expenseRepository.GetByIdAsync(query.ExpenseId, cancellationToken);

        if (expense is null)
        {
            return null;
        }

        return new ExpenseDto(expense.Id, expense.EmployeeId, expense.Description, expense.Amount, expense.Status,
            expense.CreatedAt);
    }
}
