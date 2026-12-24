using Axiom.Domain.Entities;

namespace Axiom.Application.Interfaces;

public interface IExpenseRepository
{
    Task AddAsync(ExpenseRequest expenseRequest, CancellationToken cancellationToken);
    Task<ExpenseRequest?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<IReadOnlyList<ExpenseRequest>> GetAllAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<ExpenseRequest>> GetByEmployeeIdAsync(Guid employeeId, CancellationToken cancellationToken);
}
