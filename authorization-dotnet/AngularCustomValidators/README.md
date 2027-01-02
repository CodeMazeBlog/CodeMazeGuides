Source code for [Angular Custom Validators and ASP.NET Core Identity Errors](https://code-maze.com/custom-validators-and-handling-errors-with-angular-and-asp-net-core-identity/).

## Run it

In the `CompanyEmployees` folder:

```bash
dotnet restore
dotnet ef database update
dotnet run
```

In the `AngularClient` folder:

```bash
npm install
npx ng serve
```

The API listens on `https://localhost:5001`, the client on `http://localhost:4200`. The connection string points to SQL Server LocalDB.

The `dotnet ef` commands need the EF Core tool: `dotnet tool install --global dotnet-ef`.
