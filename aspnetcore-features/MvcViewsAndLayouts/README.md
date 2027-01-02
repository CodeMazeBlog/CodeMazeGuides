# Views, Partial Views, and Layouts in ASP.NET Core MVC

Source code for the article [Views, Partial Views, and Layouts in ASP.NET Core MVC](https://code-maze.com/views-partial-views-and-layouts-in-asp-net-core-mvc/).

- `BookStoreWithData`: the MVC application of the previous part of the series, with a smaller `BooksController`, views built with tag helpers, and the `_Authors` partial view.
- `MvcViewsAndLayouts.Tests`: tests that run the application with a SQLite database in memory.

The connection string in `appsettings.json` points to SQL Server Express LocalDB. Create the database and run the application:

```
dotnet ef database update --project BookStoreWithData
dotnet run --project BookStoreWithData --launch-profile https
```

Then, open `/Books`. Run the tests with `dotnet test`.
