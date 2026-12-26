using CompanyEmployees.Data;
using CompanyEmployees.DataTransferObjects;
using CompanyEmployees.Models;
using Microsoft.AspNetCore.JsonPatch.SystemTextJson;
using Microsoft.AspNetCore.Mvc;

namespace CompanyEmployees.Controllers;

[Route("api/companies/{companyId}/employees")]
[ApiController]
public class EmployeesController : ControllerBase
{
    private readonly RepositoryContext _context;
    private readonly ILogger<EmployeesController> _logger;

    public EmployeesController(RepositoryContext context, ILogger<EmployeesController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet("{id}")]
    public IActionResult GetEmployeeForCompany(Guid companyId, Guid id)
    {
        var employee = GetEmployee(companyId, id);
        if (employee == null)
            return NotFound();

        return Ok(new EmployeeDto
        {
            Id = employee.Id,
            Name = employee.Name,
            Age = employee.Age,
            Position = employee.Position
        });
    }

    [HttpPatch("{id}")]
    public IActionResult PartiallyUpdateEmployeeForCompany(Guid companyId, Guid id,
        [FromBody] JsonPatchDocument<EmployeeForUpdateDto> patchDoc)
    {
        var employeeEntity = GetEmployee(companyId, id);
        if (employeeEntity == null)
            return NotFound();

        var employeeToPatch = new EmployeeForUpdateDto
        {
            Name = employeeEntity.Name,
            Age = employeeEntity.Age,
            Position = employeeEntity.Position
        };

        patchDoc.ApplyTo(employeeToPatch, error =>
            ModelState.AddModelError(nameof(patchDoc), error.ErrorMessage));

        if (!ModelState.IsValid || !TryValidateModel(employeeToPatch))
            return ValidationProblem(ModelState);

        employeeEntity.Name = employeeToPatch.Name;
        employeeEntity.Age = employeeToPatch.Age;
        employeeEntity.Position = employeeToPatch.Position;
        _context.SaveChanges();

        return NoContent();
    }

    private Employee? GetEmployee(Guid companyId, Guid id)
    {
        var employee = _context.Employees
            .SingleOrDefault(e => e.CompanyId == companyId && e.Id == id);

        if (employee == null)
            _logger.LogInformation("Employee with id: {Id} doesn't exist in the database.", id);

        return employee;
    }
}
