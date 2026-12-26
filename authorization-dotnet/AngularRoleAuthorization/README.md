Source code for [Angular Role-Based Authorization with ASP.NET Core Identity](https://code-maze.com/angular-role-based-authorization-with-aspnet-identity/).

## Run it

In the `CompanyEmployees` folder:

```bash
dotnet restore
dotnet user-secrets set "JwtSettings:securityKey" "<at least 32 characters>"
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
