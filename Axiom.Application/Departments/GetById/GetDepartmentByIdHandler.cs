using Axiom.Application.Departments.DTOs;
using Axiom.Application.Interfaces;

namespace Axiom.Application.Departments.GetById;

public class GetDepartmentByIdHandler
{
    private readonly IDepartmentRepository _departmentRepository;

    public GetDepartmentByIdHandler(IDepartmentRepository departmentRepository)
    {
        _departmentRepository = departmentRepository;
    }

    public async Task<DepartmentDto?> HandleAsync(GetDepartmentByIdQuery query, CancellationToken cancellationToken)
    {
        var department = await _departmentRepository.GetByIdAsync(query.DepartmentId, cancellationToken);

        if (department is null)
        {
            return null;
        }

        return new DepartmentDto(department.Id, department.Name, department.MonthlyBudget, department.UsedBudget,
            department.AvailableBudget, department.IsActive, department.CreatedAt);
    }
}
