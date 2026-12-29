using Axiom.Domain.Enums;
using Axiom.Domain.Exceptions;

namespace Axiom.Domain.Entities;

public class ExpenseRequest
{
    public Guid Id { get; private set; }
    public Guid EmployeeId { get; private set; }
    public string Description { get; private set; }
    public decimal Amount { get; private set; }
    public ExpenseStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public ExpenseRequest(Guid employeeId, string description, decimal amount)
    {
        if (employeeId == Guid.Empty)
        {
            throw new ArgumentException("EmployeeId cannot be empty.", nameof(employeeId));
        }

        ValidateDescription(description);
        ValidateAmount(amount);

        Id = Guid.NewGuid();
        EmployeeId = employeeId;
        Description = description.Trim();
        Amount = amount;
        Status = ExpenseStatus.Pending;
        CreatedAt = DateTime.UtcNow;
    }

    public void Approve()
    {
        EnsurePending();

        Status = ExpenseStatus.Approved;
    }

    public void Reject()
    {
        EnsurePending();

        Status = ExpenseStatus.Rejected;
    }

    public void Update(string description, decimal amount)
    {
        EnsurePending();

        ValidateDescription(description);
        ValidateAmount(amount);

        Description = description.Trim();
        Amount = amount;
    }

    private void EnsurePending()
    {
        if (Status != ExpenseStatus.Pending)
        {
            throw new DomainException("Only pending expenses can be modified.");
        }
    }

    private static void ValidateDescription(string description)
    {
        if (string.IsNullOrWhiteSpace(description))
        {
            throw new ArgumentException("Description cannot be null or whitespace.", nameof(description));
        }
    }

    private static void ValidateAmount(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be greater than zero.");
        }
    }
}
