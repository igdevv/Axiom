using Axiom.Domain.Enums;

namespace Axiom.Application.Expenses.DTOs;

public record ExpenseDto(
    Guid Id,
    Guid EmployeeId,
    string Description,
    decimal Amount,
    ExpenseStatus Status,
    DateTime CreatedAt);
