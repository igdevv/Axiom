using Axiom.Api.Contracts.Employees;
using Axiom.Application.Employees.Create;
using Axiom.Application.Employees.GetAll;
using Axiom.Application.Employees.GetById;
using Microsoft.AspNetCore.Mvc;

namespace Axiom.Api.Controllers;

[ApiController]
[Route("api/employees")]
public class EmployeesController: ControllerBase
{
    private readonly CreateEmployeeHandler _createEmployeeHandler;
    private readonly GetAllEmployeesHandler _getAllEmployeesHandler;
    private readonly GetEmployeeByIdHandler _getEmployeeByIdHandler;

    public EmployeesController(CreateEmployeeHandler createEmployeeHandler, GetAllEmployeesHandler getAllEmployeesHandler,
        GetEmployeeByIdHandler getEmployeeByIdHandler)
	{
        _createEmployeeHandler = createEmployeeHandler;
        _getAllEmployeesHandler = getAllEmployeesHandler;
        _getEmployeeByIdHandler = getEmployeeByIdHandler;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var employees = await _getAllEmployeesHandler.HandleAsync(cancellationToken);

        return Ok(employees);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var query = new GetEmployeeByIdQuery(id);

        var employee = await _getEmployeeByIdHandler.HandleAsync(query, cancellationToken);

        if (employee is null)
        {
            return NotFound("El recurso solicitado no existe.");
        }

        return Ok(employee);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateEmployeeRequest request, CancellationToken cancellationToken)
    {
        var command = new CreateEmployeeCommand(request.FullName, request.Email, request.DepartmentId);

        var id = await _createEmployeeHandler.HandleAsync(command, cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }
}
