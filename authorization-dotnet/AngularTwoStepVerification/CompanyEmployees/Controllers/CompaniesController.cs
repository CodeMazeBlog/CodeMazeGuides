using CompanyEmployees.Contracts;
using CompanyEmployees.Entities.DataTransferObjects;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CompanyEmployees.Controllers;

[Route("api/companies")]
[Authorize]
[ApiController]
public class CompaniesController : ControllerBase
{
    private readonly IRepositoryManager _repository;

    public CompaniesController(IRepositoryManager repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public IActionResult GetCompanies()
    {
        var companies = _repository.Company.GetAllCompanies(trackChanges: false);

        var companiesDto = companies.Select(c => new CompanyDto
        {
            Id = c.Id,
            Name = c.Name,
            FullAddress = string.Join(' ', c.Address, c.Country)
        });

        return Ok(companiesDto);
    }

    [HttpGet("Privacy")]
    [Authorize(Roles = "Administrator")]
    public IActionResult Privacy()
    {
        var claims = User.Claims
            .Select(c => new { c.Type, c.Value })
            .ToList();

        return Ok(claims);
    }
}
