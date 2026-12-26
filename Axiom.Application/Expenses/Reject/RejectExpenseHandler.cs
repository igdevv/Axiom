using Axiom.Application.Interfaces;

namespace Axiom.Application.Expenses.Reject;

public class RejectExpenseHandler
{
    private readonly IExpenseRepository _expenseRepository;
    private readonly IUnitOfWork _unitOfWork;

    public RejectExpenseHandler(IExpenseRepository expenseRepository, IUnitOfWork unitOfWork)
    {
        _expenseRepository = expenseRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task HandleAsync(RejectExpenseCommand command, CancellationToken cancellationToken)
    {
        var expense = await _expenseRepository.GetByIdAsync(command.ExpenseId, cancellationToken);

        if (expense is null)
        {
            throw new InvalidOperationException("The requested resource does not exist.");
        }

        expense.Reject();

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
