using HandlingCommandTimeoutWithDapper.Model;
using HandlingCommandTimeoutWithDapper.Repository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace HandlingCommandTimeoutWithDapper.Controllers;

[ApiController]
[Route("[controller]")]
public class CompanyController(CompanyRepository companyRepo) : ControllerBase
{
    [HttpGet("{id:guid}", Name = "timeoutInConnectionString")]
    public async Task<ActionResult<Company>> GetCompanyWithTimeoutInConnectionString(Guid id)
    {
        var company = await companyRepo.GetCompanyWithTimeoutInConnectionString(id);

        return company is null ? NotFound() : Ok(company);
    }

    [HttpGet("timeoutInQueryMultiple")]
    public async Task<ActionResult<IEnumerable<Company>>> GetCompaniesWithTimeoutInQueryMultiple()
    {
        var companies = await companyRepo.GetCompaniesWithTimeoutInQueryMultiple();

        return Ok(companies);
    }

    [HttpGet("slowQuery")]
    public async Task<ActionResult<IEnumerable<Company>>> GetCompaniesWithSlowQuery()
    {
        try
        {
            var companies = await companyRepo.GetCompaniesWithSlowQuery();

            return Ok(companies);
        }
        catch (SqlException ex) when (ex.Number == -2)
        {
            return Problem("The database query timed out.", statusCode: StatusCodes.Status504GatewayTimeout);
        }
    }
}
