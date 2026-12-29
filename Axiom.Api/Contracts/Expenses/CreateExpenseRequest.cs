using Axiom.Api.Validation;
using System.ComponentModel.DataAnnotations;

namespace Axiom.Api.Contracts.Expenses;

public record CreateExpenseRequest(
    [NotEmptyGuid(ErrorMessage = "EmployeeId cannot be empty.")]
    Guid EmployeeId,

    [Required]
    [StringLength(500)]
    string Description,

    [Range(typeof(decimal), "0.01", "9999999999999999.99")]
    decimal Amount);
