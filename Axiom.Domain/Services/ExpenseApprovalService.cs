using Axiom.Domain.Entities;
using Axiom.Domain.Enums;
using Axiom.Domain.Exceptions;

namespace Axiom.Domain.Services;

public class ExpenseApprovalService
{
    public void Approve(ExpenseRequest expense, Employee employee, Department department)
    {
        ArgumentNullException.ThrowIfNull(expense);
        ArgumentNullException.ThrowIfNull(employee);
        ArgumentNullException.ThrowIfNull(department);

        if (expense.EmployeeId != employee.Id)
        {
            throw new InvalidOperationException("The expense does not belong to the employee.");
        }

        if (!employee.IsActive)
        {
            throw new InvalidOperationException("The employee must be active");
        }

        if (employee.DepartmentId != department.Id)
        {
            throw new InvalidOperationException("The employee must belong to the assigned department.");
        }

        if (!department.IsActive)
        {
            throw new InvalidOperationException("The department must be active.");
        }

        if (expense.Status != ExpenseStatus.Pending)
        {
            throw new DomainException("Only pending expenses can be approved.");
        }

        if (expense.Amount > department.AvailableBudget)
        {
            throw new InvalidOperationException("Insufficient available budget.");
        }

        department.ConsumeBudget(expense.Amount);
        expense.Approve();
    }
}
