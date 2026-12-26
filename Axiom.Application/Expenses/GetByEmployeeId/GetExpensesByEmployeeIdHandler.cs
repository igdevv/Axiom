using Axiom.Application.Expenses.DTOs;
using Axiom.Application.Interfaces;
using Axiom.Domain.Entities;

namespace Axiom.Application.Expenses.GetByEmployeeId;

public class GetExpensesByEmployeeIdHandler
{
    private readonly IExpenseRepository _expenseRepository;

    public GetExpensesByEmployeeIdHandler(IExpenseRepository expenseRepository)
    {
        _expenseRepository = expenseRepository;
    }

    public async Task<IReadOnlyList<ExpenseDto>> HandleAsync(GetExpensesByEmployeeIdQuery query, 
        CancellationToken cancellationToken)
    {
        var expenses = await _expenseRepository.GetByEmployeeIdAsync(query.EmployeeId, cancellationToken);

        return expenses.Select(e => new ExpenseDto(
            e.Id,
            e.EmployeeId,
            e.Description,
            e.Amount,
            e.Status,
            e.CreatedAt)).ToList();

        
    }
}
