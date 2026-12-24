namespace Axiom.Domain.Entities;

public class Department
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public decimal MonthlyBudget { get; private set; }
    public decimal UsedBudget { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public decimal AvailableBudget => MonthlyBudget - UsedBudget;

    public Department(string name, decimal monthlyBudget)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name cannot be empty.", nameof(name));
        }

        if (monthlyBudget <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(monthlyBudget), "Monthly Budget must be greather than zero.");
        }

        Id = Guid.NewGuid();
        Name = name.Trim();
        MonthlyBudget = monthlyBudget;
        UsedBudget = 0m;
        IsActive = true;
        CreatedAt = DateTime.UtcNow;
    }

    public void ConsumeBudget(decimal amount)
    {
        if (!IsActive)
        {
            throw new InvalidOperationException("The department must be active.");
        }

        if (amount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be greater than zero.");
        }

        if (amount > AvailableBudget)
        {
            throw new InvalidOperationException("The amount cannot exceed the available budget.");
        }

        UsedBudget += amount;
    }

    public void ReleaseBudget(decimal amount)
    {
        if (!IsActive)
        {
            throw new InvalidOperationException("The department must be active.");
        }

        if (amount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "The amount must be greater than zero.");
        }

        if (amount > UsedBudget)
        {
            throw new InvalidOperationException("The amount cannot exceed the budget used.");
        }

        UsedBudget -= amount;
    }

    public void ChangeMonthlyBudget(decimal newBudget)
    {
        if (!IsActive)
        {
            throw new InvalidOperationException("The department must be active.");
        }

        if (newBudget <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(newBudget), "The Neew Budget must be greater than zero.");
        }

        if (newBudget < UsedBudget)
        {
            throw new InvalidOperationException("The new budget cannot be lower than the budget used.");
        }

        if (newBudget == MonthlyBudget)
        {
            throw new InvalidOperationException("The new budget must be different from the current monthly budget.");
        }

        MonthlyBudget = newBudget;
    }
}
