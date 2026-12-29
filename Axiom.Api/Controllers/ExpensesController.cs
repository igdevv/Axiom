using Axiom.Api.Contracts.Expenses;
using Axiom.Application.Expenses.Create;
using Axiom.Application.Expenses.GetAll;
using Axiom.Application.Expenses.GetById;
using Axiom.Application.Expenses.GetByEmployeeId;
using Axiom.Application.Expenses.Approve;
using Axiom.Application.Expenses.Reject;
using Microsoft.AspNetCore.Mvc;

namespace Axiom.Api.Controllers;

[ApiController]
[Route("api/expenses")]
public class ExpensesController : ControllerBase
{
    private readonly CreateExpenseHandler _createExpenseHandler;
    private readonly GetAllExpensesHandler _getAllExpensesHandler;
    private readonly GetExpenseByIdHandler _getExpenseByIdHandler;
    private readonly GetExpensesByEmployeeIdHandler _getExpensesByEmployeeIdHandler;
    private readonly ApproveExpenseHandler _approveExpenseHandler;
    private readonly RejectExpenseHandler _rejectExpenseHandler;

    public ExpensesController(CreateExpenseHandler createExpenseHandler, GetAllExpensesHandler getAllExpensesHandler,
        GetExpenseByIdHandler getExpenseByIdHandler, GetExpensesByEmployeeIdHandler getExpensesByEmployeeIdHandler,
        ApproveExpenseHandler approveExpenseHandler,RejectExpenseHandler rejectExpenseHandler)
    {
        _createExpenseHandler = createExpenseHandler;
        _getAllExpensesHandler = getAllExpensesHandler;
        _getExpenseByIdHandler = getExpenseByIdHandler;
        _getExpensesByEmployeeIdHandler = getExpensesByEmployeeIdHandler;
        _approveExpenseHandler = approveExpenseHandler;
        _rejectExpenseHandler = rejectExpenseHandler;
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateExpenseRequest request, CancellationToken cancellationToken)
    {
        var command = new CreateExpenseCommand(request.EmployeeId, request.Description, request.Amount);

        var id = await _createExpenseHandler.HandleAsync(command, cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var expenses = await _getAllExpensesHandler.HandleAsync(cancellationToken);

        return Ok(expenses);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var query = new GetExpenseByIdQuery(id);

        var expense = await _getExpenseByIdHandler.HandleAsync(query, cancellationToken);

        if (expense is null)
        {
            return NotFound("El recurso solicitado no existe.");
        }

        return Ok(expense);
    }

    [HttpGet("employee/{employeeId:guid}")]
    public async Task<IActionResult> GetByEmployeeId(Guid employeeId, CancellationToken cancellationToken)
    {
        var query = new GetExpensesByEmployeeIdQuery(employeeId);

        var expenses = await _getExpensesByEmployeeIdHandler.HandleAsync(query, cancellationToken);

        return Ok(expenses);
    }

    [HttpPost("{id:guid}/approve")]
    public async Task<IActionResult> Approve(Guid id, CancellationToken cancellationToken)
    {
        var command = new ApproveExpenseCommand(id);

        await _approveExpenseHandler.HandleAsync(command, cancellationToken);

        return NoContent();
    }

    [HttpPost("{id:guid}/reject")]
    public async Task<IActionResult> Reject(Guid id, CancellationToken cancellationToken)
    {
        var command = new RejectExpenseCommand(id);

        await _rejectExpenseHandler.HandleAsync(command, cancellationToken);

        return NoContent();
    }
}