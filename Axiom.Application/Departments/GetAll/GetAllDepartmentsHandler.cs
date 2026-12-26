using Axiom.Application.Departments.DTOs;
using Axiom.Application.Interfaces;

namespace Axiom.Application.Departments.GetAll;

public class GetAllDepartmentsHandler
{
    private readonly IDepartmentRepository _departmentRepository;

    public GetAllDepartmentsHandler(IDepartmentRepository departmentRepository)
    {
        _departmentRepository = departmentRepository;
    }

    public async Task<IReadOnlyList<DepartmentDto>> HandleAsync(CancellationToken cancellationToken)
    {
        var departments = await _departmentRepository.GetAllAsync(cancellationToken);

        return departments.Select(d => new DepartmentDto(
            d.Id,
            d.Name,
            d.MonthlyBudget,
            d.UsedBudget,
            d.AvailableBudget,
            d.IsActive,
            d.CreatedAt)).ToList();
    }
}
