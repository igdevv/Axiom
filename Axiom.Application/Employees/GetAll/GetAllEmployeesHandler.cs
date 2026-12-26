using Axiom.Application.Employees.DTOs;
using Axiom.Application.Interfaces;

namespace Axiom.Application.Employees.GetAll;

public class GetAllEmployeesHandler
{
    private readonly IEmployeeRepository _employeeRepository;

    public GetAllEmployeesHandler(IEmployeeRepository employeeRepository)
    {
        _employeeRepository = employeeRepository;
    }

    public async Task<IReadOnlyList<EmployeeDto>> HandleAsync(CancellationToken cancellationToken)
    {
        var employees = await _employeeRepository.GetAllAsync(cancellationToken);

        return employees.Select(e => new EmployeeDto(
            e.Id,
            e.FullName,
            e.Email,
            e.DepartmentId,
            e.IsActive,
            e.CreatedAt)).ToList();
    }
}
