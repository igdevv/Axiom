using Axiom.Api.Validation;
using System.ComponentModel.DataAnnotations;

namespace Axiom.Api.Contracts.Employees;

public record CreateEmployeeRequest(
    [Required]
    [StringLength(150)]
    string FullName,


    [Required]
    [EmailAddress]
    [StringLength(254)]
    string Email,

    [NotEmptyGuid(ErrorMessage = "DepartmentId cannot be empty.")]
    Guid DepartmentId);
