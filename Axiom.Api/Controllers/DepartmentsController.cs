using Axiom.Api.Contracts.Departments;
using Axiom.Application.Departments.Create;
using Axiom.Application.Departments.GetAll;
using Axiom.Application.Departments.GetById;
using Microsoft.AspNetCore.Mvc;

namespace Axiom.Api.Controllers;

[ApiController]
[Route("api/departments")]
public class DepartmentsController: ControllerBase
{
    private readonly CreateDepartmentHandler _createDepartmentHandler;
    private readonly GetDepartmentByIdHandler _getDepartmentByIdHandler;
    private readonly GetAllDepartmentsHandler _getAllDepartmentsHandler;

    public DepartmentsController(CreateDepartmentHandler createDepartmentHandler, GetDepartmentByIdHandler getDepartmentByIdHandler,
        GetAllDepartmentsHandler getAllDepartmentsHandler)
    {
        _createDepartmentHandler = createDepartmentHandler;
        _getDepartmentByIdHandler = getDepartmentByIdHandler;
        _getAllDepartmentsHandler = getAllDepartmentsHandler;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var departments = await _getAllDepartmentsHandler.HandleAsync(cancellationToken);

        return Ok(departments);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var query = new GetDepartmentByIdQuery(id);

        var department = await _getDepartmentByIdHandler.HandleAsync(query, cancellationToken);

        if (department is null)
        {
            return NotFound("El recurso solicitado no existe.");
        }

        return Ok(department);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateDepartmentRequest request, CancellationToken cancellationToken)
    {
        var command = new CreateDepartmentCommand(request.Name, request.MonthlyBudget);

        var id = await _createDepartmentHandler.HandleAsync(command, cancellationToken);

        return CreatedAtAction(nameof(GetById), new {id}, new {id});
    }
}
