using Axiom.Application.Exceptions;
using Axiom.Application.Interfaces;
using Axiom.Domain.Entities;
using Axiom.Domain.Exceptions;

namespace Axiom.Application.Expenses.Create;

public class CreateExpenseHandler
{
    private readonly IExpenseRepository _expenseRepository;
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateExpenseHandler(IExpenseRepository expenseRepository, IEmployeeRepository employeeRepository,
        IUnitOfWork unitOfWork)
    {
        _expenseRepository = expenseRepository;
        _employeeRepository = employeeRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> HandleAsync(CreateExpenseCommand command, CancellationToken cancellationToken)
    {
        var employee = await _employeeRepository.GetByIdAsync(command.EmployeeId, cancellationToken);

        if (employee is null)
        {
            throw new NotFoundException("The requested employee does not exist");
        }

        if (!employee.IsActive)
        {
            throw new DomainException("The employee must be active");
        }

        var expense = new ExpenseRequest(command.EmployeeId, command.Description, command.Amount);

        await _expenseRepository.AddAsync(expense, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return expense.Id;
    }
}
