using System.ComponentModel.DataAnnotations;
using System.Net;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using WorkingWithDI.Models;
using WorkingWithDI.Models.Repository;
using WorkingWithDI.Models.Services;

namespace MvcDependencyInjection.Tests;

public class DependencyInjectionTests
{
    private static readonly Dictionary<string, string> _validBook = new()
    {
        ["Title"] = "The Hobbit",
        ["Genre"] = "Thriller",
        ["Price"] = "12",
        ["PublishDate"] = "1937-09-21"
    };

    [Fact]
    public async Task EmployeeIndex_ShowsTheEmployeesOfTheRepository()
    {
        using var app = new TestApp();

        var html = await app.CreateBrowser().GetStringAsync("/Employee");

        Assert.Contains("<td>John</td>", html);
        Assert.Contains("<td>Doe</td>", html);
    }

    [Fact]
    public async Task EmployeeIndex_UsesTheRepositoryThatIsRegistered()
    {
        using var app = new TestApp(services => services.AddScoped<IDataRepository<Employee>, OtherRepository>());

        var html = await app.CreateBrowser().GetStringAsync("/Employee");

        Assert.Contains("<td>Anna</td>", html);
        Assert.DoesNotContain("<td>John</td>", html);
    }

    [Fact]
    public void AddedEmployee_IsStillThereInTheNextScope()
    {
        using var app = new TestApp();
        using (var scope = app.Services.CreateScope())
        {
            scope.ServiceProvider.GetRequiredService<IDataRepository<Employee>>().Add(new Employee { Id = 3, Name = "Mark" });
        }

        using var nextScope = app.Services.CreateScope();
        var employees = nextScope.ServiceProvider.GetRequiredService<IDataRepository<Employee>>().GetAll();

        Assert.Contains(employees, employee => employee.Name == "Mark");
    }

    [Fact]
    public async Task CreateForm_ListsTheGenresOfTheInjectedService()
    {
        using var app = new TestApp();

        var html = await app.CreateBrowser().GetStringAsync("/Books/Create");

        foreach (var genre in new BooksLookupService().GetGenres())
        {
            Assert.Contains($"<option>{genre}</option>", html);
        }
    }

    [Fact]
    public async Task CreateForm_SendsTheSelectedGenre()
    {
        using var app = new TestApp();

        var response = await TestApp.SubmitFormAsync(app.CreateBrowser(), "/Books/Create", _validBook);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Received: The Hobbit, Thriller", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task CreateForm_LeftEmpty_ShowsTheValidationMessages()
    {
        using var app = new TestApp();

        var response = await TestApp.SubmitFormAsync(app.CreateBrowser(), "/Books/Create", []);
        var html = await response.Content.ReadAsStringAsync();

        Assert.Contains("The Book Title field is required.", html);
        Assert.Contains("The value &#x27;&#x27; is invalid.", html);
    }

    [Fact]
    public void BookWithoutTitleAndGenre_IsNotValid()
    {
        var book = new Book { Price = 12 };
        var errors = new List<ValidationResult>();

        Assert.False(Validator.TryValidateObject(book, new ValidationContext(book), errors));
        Assert.Equal(["The Book Title field is required.", "The Genre field is required."], errors.Select(error => error.ErrorMessage));
    }

    [Fact]
    public async Task CreateBook_WithoutTheAntiforgeryToken_IsRefused()
    {
        using var app = new TestApp();

        var response = await app.CreateBrowser().PostAsync("/Books/Create", new FormUrlEncodedContent(_validBook));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task UnregisteredRepository_FailsWhenTheControllerIsCreated()
    {
        using var app = new TestApp(services => services.RemoveAll<IDataRepository<Employee>>());

        var response = await app.CreateBrowser().GetAsync("/Employee");
        var page = WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync());

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.Contains("Unable to resolve service for type 'WorkingWithDI.Models.Repository.IDataRepository`1[WorkingWithDI.Models.Employee]' while attempting to activate 'WorkingWithDI.Controllers.EmployeeController'.", page);
    }

    [Fact]
    public async Task UnregisteredLookupService_FailsWhenTheViewIsRendered()
    {
        using var app = new TestApp(services => services.RemoveAll<BooksLookupService>());

        var response = await app.CreateBrowser().GetAsync("/Books/Create");
        var page = WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync());

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.Contains("No service for type 'WorkingWithDI.Models.Services.BooksLookupService' has been registered.", page);
    }

    private class OtherRepository : IDataRepository<Employee>
    {
        public IEnumerable<Employee> GetAll() => [new Employee { Id = 7, Name = "Anna" }];

        public void Add(Employee employee) => throw new NotSupportedException();
    }
}
