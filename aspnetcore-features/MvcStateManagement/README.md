# State Management in ASP.NET Core MVC

The sample application for the article [State Management in ASP.NET Core MVC](https://code-maze.com/state-management-in-asp-net-core-mvc/), part of our ASP.NET Core MVC series.

It shows cookies, session state, query strings, hidden fields, TempData, ViewData and ViewBag.

Run the application over HTTPS, because the `UserName` cookie is marked as `Secure`:

```bash
cd StateManagement
dotnet run --launch-profile https
```

Run the tests from this folder:

```bash
dotnet test
```
