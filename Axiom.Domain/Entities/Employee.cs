namespace Axiom.Domain.Entities;

public class Employee
{
    public Guid Id { get; private set; }
    public string FullName { get; private set; }
    public string Email { get; private set; }
    public Guid DepartmentId { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public Employee(string fullName, string email, Guid departmentId)
    {
        if (string.IsNullOrWhiteSpace(fullName))
        {
            throw new ArgumentException("Full name cannot be empty.", nameof(fullName));
        }

        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ArgumentException("Email cannot be empty.", nameof(email));
        }

        if (departmentId == Guid.Empty)
        {
            throw new ArgumentException("DepartmentId cannot be empty.", nameof(departmentId));
        }

        Id = Guid.NewGuid();
        FullName = fullName.Trim();
        Email = email.Trim().ToLowerInvariant();
        DepartmentId = departmentId;
        IsActive = true;
        CreatedAt = DateTime.UtcNow;
    }

    public void Activate()
    {
        if (IsActive)
        {
            throw new InvalidOperationException("Only employees who are not active can be activated.");
        }

        IsActive = true;
    }

    public void Deactivate()
    {
        if (!IsActive)
        {
            throw new InvalidOperationException("Only active employees can be deactivated");
        }

        IsActive = false;
    }

    public void ChangeDepartment(Guid newDepartment)
    {
        if (!IsActive)
        {
            throw new InvalidOperationException("The employee must be active");
        }

        if (newDepartment == Guid.Empty)
        {
            throw new ArgumentException("The new department cannot be empty.", nameof(newDepartment));
        }

        if (DepartmentId == newDepartment)
        {
            throw new InvalidOperationException("The new department cannot be the same as the current department.");
        }

        DepartmentId = newDepartment;

    }


}
