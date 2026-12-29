using System.ComponentModel.DataAnnotations;

namespace Axiom.Api.Contracts.Departments;

public record CreateDepartmentRequest(
    [Required]
    [StringLength(150)]
    string Name,

    [Range(typeof(decimal), "0.01", "9999999999999999.99")]
    decimal MonthlyBudget);
