using Axiom.Application.Interfaces;
using Axiom.Domain.Entities;
using Axiom.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Axiom.Infrastructure.Repositories;

public class ExpenseRepository : IExpenseRepository
{
    private readonly AppDbContext _dbContext;

    public ExpenseRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    public async Task AddAsync(ExpenseRequest expenseRequest, CancellationToken cancellationToken)
    {
        await _dbContext.Expenses.AddAsync(expenseRequest, cancellationToken);
    }

    public async Task<IReadOnlyList<ExpenseRequest>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await _dbContext.Expenses.ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<ExpenseRequest>> GetByEmployeeIdAsync(Guid employeeId, CancellationToken cancellationToken)
    {
        return await _dbContext
            .Expenses.Where(e => e.EmployeeId == employeeId)
            .ToListAsync(cancellationToken);
    }

    public async Task<ExpenseRequest?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _dbContext.Expenses.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
    }
}
