using Axiom.Application.Expenses.DTOs;
using Axiom.Application.Interfaces;

namespace Axiom.Application.Expenses.GetAll;

public class GetAllExpensesHandler
{
    private readonly IExpenseRepository _expenseRepository;

    public GetAllExpensesHandler(IExpenseRepository expenseRepository)
    {
        _expenseRepository = expenseRepository;
    }

    public async Task<IReadOnlyList<ExpenseDto>> HandleAsync(CancellationToken cancellationToken)
    {
        var expenses = await _expenseRepository.GetAllAsync(cancellationToken);

        return expenses.Select(e => new ExpenseDto(
            e.Id,
            e.EmployeeId,
            e.Description,
            e.Amount,
            e.Status,
            e.CreatedAt)).ToList();
    }
}
