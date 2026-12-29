using Axiom.Application.Exceptions;
using Axiom.Application.Interfaces;
using Axiom.Domain.Entities;
using Axiom.Domain.Exceptions;

namespace Axiom.Application.Employees.Create;

public class CreateEmployeeHandler
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IDepartmentRepository _departmentRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateEmployeeHandler(IEmployeeRepository employeeRepository, 
        IDepartmentRepository departmentRepository, IUnitOfWork unitOfWork)
    {
        _employeeRepository = employeeRepository;
        _departmentRepository = departmentRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> HandleAsync(CreateEmployeeCommand command, CancellationToken cancellationToken)
    {
        var department = await _departmentRepository.GetByIdAsync(command.DepartmentId, cancellationToken);

        if (department is null)
        {
            throw new NotFoundException("The requested department does not exist.");
        }

        if (!department.IsActive)
        {
            throw new DomainException("The requested department is inactive.");
        }

        var employee = new Employee(command.FullName, command.Email, command.DepartmentId);

        await _employeeRepository.AddAsync(employee, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return employee.Id;
    }

}
