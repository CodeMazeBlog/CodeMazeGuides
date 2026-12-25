# Working with Data in ASP.NET Core MVC

Source code for the article [Working with Data in ASP.NET Core MVC](https://code-maze.com/working-with-data-in-asp-net-core-mvc/).

- `BookStoreWithData`: the MVC application with the scaffolded `BooksController`, its views, the `BookStoreWithDataContext` class, and the migrations `InitialCreate` and `SeedBooks`.
- `MvcWorkingWithData.Tests`: tests that run the application with a SQLite database in memory.

The connection string in `appsettings.json` points to SQL Server Express LocalDB. Create the database and run the application:

```
dotnet ef database update --project BookStoreWithData
dotnet run --project BookStoreWithData --launch-profile https
```

Then, open `/Books`. Run the tests with `dotnet test`.
