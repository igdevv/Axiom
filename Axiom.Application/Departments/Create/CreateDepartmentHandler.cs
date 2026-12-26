using Axiom.Application.Interfaces;
using Axiom.Domain.Entities;

namespace Axiom.Application.Departments.Create;

public class CreateDepartmentHandler
{
    private readonly IDepartmentRepository _departmentRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateDepartmentHandler(IDepartmentRepository departmentRepository, IUnitOfWork unitOfWork)
    {
        _departmentRepository = departmentRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> HandleAsync(CreateDepartmentCommand command, CancellationToken cancellationToken)
    {
        var department = new Department(command.Name, command.MonthlyBudget);

        await _departmentRepository.AddAsync(department, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return department.Id;
    }
}
