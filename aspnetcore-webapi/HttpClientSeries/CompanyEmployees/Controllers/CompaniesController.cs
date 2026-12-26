using CompanyEmployees.Data;
using CompanyEmployees.DataTransferObjects;
using CompanyEmployees.Models;
using Microsoft.AspNetCore.Mvc;

namespace CompanyEmployees.Controllers;

[Route("api/companies")]
[ApiController]
public class CompaniesController : ControllerBase
{
    private readonly RepositoryContext _context;
    private readonly ILogger<CompaniesController> _logger;

    public CompaniesController(RepositoryContext context, ILogger<CompaniesController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult GetCompanies()
    {
        return Ok(GetAllCompanies());
    }

    [HttpGet("slow")]
    public async Task<IActionResult> GetCompaniesSlowly(CancellationToken cancellationToken)
    {
        _logger.LogInformation("The slow request started.");

        try
        {
            await Task.Delay(TimeSpan.FromSeconds(5), cancellationToken);
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("The client canceled the slow request.");
            throw;
        }

        return Ok(GetAllCompanies());
    }

    [HttpGet("{id}", Name = "CompanyById")]
    public IActionResult GetCompany(Guid id)
    {
        var company = _context.Companies.Find(id);
        if (company == null)
        {
            _logger.LogInformation("Company with id: {Id} doesn't exist in the database.", id);
            return NotFound();
        }

        return Ok(ToDto(company));
    }

    [HttpPost]
    public IActionResult CreateCompany([FromBody] CompanyForCreationDto company)
    {
        var companyEntity = new Company
        {
            Name = company.Name,
            Address = company.Address,
            Country = company.Country
        };

        _context.Companies.Add(companyEntity);
        _context.SaveChanges();

        var companyToReturn = ToDto(companyEntity);

        return CreatedAtRoute("CompanyById", new { id = companyToReturn.Id }, companyToReturn);
    }

    [HttpPut("{id}")]
    public IActionResult UpdateCompany(Guid id, [FromBody] CompanyForUpdateDto company)
    {
        var companyEntity = _context.Companies.Find(id);
        if (companyEntity == null)
        {
            _logger.LogInformation("Company with id: {Id} doesn't exist in the database.", id);
            return NotFound();
        }

        companyEntity.Name = company.Name;
        companyEntity.Address = company.Address;
        companyEntity.Country = company.Country;
        _context.SaveChanges();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteCompany(Guid id)
    {
        var company = _context.Companies.Find(id);
        if (company == null)
        {
            _logger.LogInformation("Company with id: {Id} doesn't exist in the database.", id);
            return NotFound();
        }

        _context.Companies.Remove(company);
        _context.SaveChanges();

        return NoContent();
    }

    private List<CompanyDto> GetAllCompanies() =>
        _context.Companies
            .OrderBy(company => company.Name)
            .Select(company => ToDto(company))
            .ToList();

    private static CompanyDto ToDto(Company company) => new()
    {
        Id = company.Id,
        Name = company.Name,
        FullAddress = string.Join(' ', company.Address, company.Country)
    };
}
