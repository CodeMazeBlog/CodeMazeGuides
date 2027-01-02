# Getting Started with ASP.NET Core MVC

Source code for the article [Getting Started with ASP.NET Core MVC](https://code-maze.com/getting-started-with-asp-net-core-mvc/).

- `BookStore`: the MVC application with the `BooksController`, its views, and the `Book` model with data annotations.
- `MvcGettingStarted.Tests`: tests that request the pages and post the Create form.

Run the application with `dotnet run --project BookStore --launch-profile https` and open `/books`, `/books/details`, and `/books/create`.

Run the tests with `dotnet test`.
