using HandlingCommandTimeoutWithDapper.Model;
using HandlingCommandTimeoutWithDapper.Repository;
using Microsoft.AspNetCore.Mvc;

namespace HandlingCommandTimeoutWithDapper.Controllers;

[ApiController]
[Route("[controller]")]
public class EmployeeController(EmployeeRepository employeeRepo) : ControllerBase
{
    [HttpGet("globalTimeout")]
    public async Task<ActionResult<IEnumerable<Employee>>> GetEmployees()
    {
        var employees = await employeeRepo.GetEmployees();

        return Ok(employees);
    }
}
