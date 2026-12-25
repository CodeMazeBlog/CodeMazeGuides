# Dependency Injection in ASP.NET Core MVC

Source code for the article [Dependency Injection in ASP.NET Core MVC](https://code-maze.com/dependency-injection-aspnetcore-mvc/).

An MVC application on .NET 11 with a repository injected into a controller and a lookup service injected into a view.

- `WorkingWithDI`: the application. `/Employee` lists the employees of `IDataRepository<Employee>`, `/Books/Create` fills its genre list from `BooksLookupService`.
- `MvcDependencyInjection.Tests`: tests that open the pages and submit the form.

Run the application from the `WorkingWithDI` folder with `dotnet run --launch-profile https`, and the tests from this folder with `dotnet test`.

The employees live in memory, so an added employee is gone after a restart.
