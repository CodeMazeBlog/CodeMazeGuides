# Filters in ASP.NET Core MVC

Source code for the article [Filters in ASP.NET Core MVC](https://code-maze.com/filters-in-asp-net-core-mvc/).

An MVC application on .NET 11 with one custom filter of each type.

| Address | Filter |
|---|---|
| `/Home/Read`, `/Home/Edit` | `AuthorizeActionFilter` allows only the `Read` permission |
| `/Cached` | `CacheResourceFilter` returns the first content again |
| `/Books/Create` | `ValidateModelAttribute` refuses an invalid book |
| `/Home/GenerateError` | `CustomExceptionFilter` shows the `CustomError` page |
| `/Home/TestResultFilter` | `AddHeaderFilter` adds a response header |

Run the application from the `MvcFilters` folder inside this one with `dotnet run --launch-profile https`, and the tests from this folder with `dotnet test`. `FilterOrderTests` shows the order in which all filter methods run.
