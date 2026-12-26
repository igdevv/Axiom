using Axiom.Application.Employees.DTOs;
using Axiom.Application.Interfaces;

namespace Axiom.Application.Employees.GetById;

public class GetEmployeeByIdHandler
{
    private readonly IEmployeeRepository _employeeRepository;

    public GetEmployeeByIdHandler(IEmployeeRepository employeeRepository)
    {
        _employeeRepository = employeeRepository;
    }

    public async Task<EmployeeDto?> HandleAsync(GetEmployeeByIdQuery query, CancellationToken cancellationToken)
    {
        var employee = await _employeeRepository.GetByIdAsync(query.EmployeeId, cancellationToken);

        if (employee is null)
        {
            return null;
        }

        return new EmployeeDto(employee.Id, employee.FullName, employee.Email, employee.DepartmentId, 
            employee.IsActive, employee.CreatedAt);

    }
}
