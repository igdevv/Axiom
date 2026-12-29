using Axiom.Application.Departments.Create;
using Axiom.Application.Departments.GetAll;
using Axiom.Application.Departments.GetById;
using Axiom.Application.Employees.Create;
using Axiom.Application.Employees.GetAll;
using Axiom.Application.Employees.GetById;
using Axiom.Application.Expenses.Approve;
using Axiom.Application.Expenses.Create;
using Axiom.Application.Expenses.GetAll;
using Axiom.Application.Expenses.GetByEmployeeId;
using Axiom.Application.Expenses.GetById;
using Axiom.Application.Expenses.Reject;
using Axiom.Domain.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Axiom.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Departments
        services.AddScoped<CreateDepartmentHandler>();
        services.AddScoped<GetDepartmentByIdHandler>();
        services.AddScoped<GetAllDepartmentsHandler>();

        // Employees
        services.AddScoped<CreateEmployeeHandler>();
        services.AddScoped<GetEmployeeByIdHandler>();
        services.AddScoped<GetAllEmployeesHandler>();

        // Expenses
        services.AddScoped<CreateExpenseHandler>();
        services.AddScoped<ApproveExpenseHandler>();
        services.AddScoped<RejectExpenseHandler>();
        services.AddScoped<GetExpenseByIdHandler>();
        services.AddScoped<GetAllExpensesHandler>();
        services.AddScoped<GetExpensesByEmployeeIdHandler>();

        // Domain Services
        services.AddScoped<ExpenseApprovalService>();

        return services;
    }
}
