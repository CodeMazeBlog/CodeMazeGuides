using Microsoft.AspNetCore.Mvc;
using WorkingWithDI.Models;
using WorkingWithDI.Models.Repository;

namespace WorkingWithDI.Controllers;

public class EmployeeController : Controller
{
    private readonly IDataRepository<Employee> _dataRepository;

    public EmployeeController(IDataRepository<Employee> dataRepository)
    {
        _dataRepository = dataRepository;
    }

    public IActionResult Index()
    {
        IEnumerable<Employee> employees = _dataRepository.GetAll();

        return View(employees);
    }
}
