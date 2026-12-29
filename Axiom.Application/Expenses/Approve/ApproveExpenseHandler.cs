using Axiom.Application.Exceptions;
using Axiom.Application.Interfaces;
using Axiom.Domain.Services;

namespace Axiom.Application.Expenses.Approve;

public class ApproveExpenseHandler
{
    private readonly IExpenseRepository _expenseRepository;
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IDepartmentRepository _departmentRepository;
    private readonly ExpenseApprovalService _approvalService;
    private readonly IUnitOfWork _unitOfWork;

    public ApproveExpenseHandler(IExpenseRepository expenseRepository, IEmployeeRepository employeeRepository,
        IDepartmentRepository departmentRepository, ExpenseApprovalService approvalService, IUnitOfWork unitOfWork)
    {
        _expenseRepository = expenseRepository;
        _employeeRepository = employeeRepository;
        _departmentRepository = departmentRepository;
        _approvalService = approvalService;
        _unitOfWork = unitOfWork;
    }

    public async Task HandleAsync(ApproveExpenseCommand command, CancellationToken cancellationToken)
    {
        var expense = await _expenseRepository.GetByIdAsync(command.ExpenseId, cancellationToken);

        if (expense is null)
        {
            throw new NotFoundException("The requested expense does not exist.");
        }

        var employee = await _employeeRepository.GetByIdAsync(expense.EmployeeId, cancellationToken);

        if (employee is null)
        {
            throw new NotFoundException("The requested employee does not exist.");
        }

        var department = await _departmentRepository.GetByIdAsync(employee.DepartmentId, cancellationToken);

        if (department is null)
        {
            throw new NotFoundException("The requested department does not exist.");
        }

        _approvalService.Approve(expense, employee, department);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
