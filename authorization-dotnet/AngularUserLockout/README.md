Source code for [User Account Lockout in Angular and ASP.NET Core Web API](https://code-maze.com/user-lockout-functionality-with-angular-and-asp-net-core-identity/).

## Run it

In the `CompanyEmployees` folder:

```bash
dotnet restore
dotnet user-secrets set "JwtSettings:securityKey" "<at least 32 characters>"
dotnet user-secrets set "EmailConfiguration:Password" "<your app password>"
dotnet ef database update
dotnet run
```

Before that, replace the mail server data in the `EmailConfiguration` section of `appsettings.json` with your own.

In the `AngularClient` folder:

```bash
npm install
npx ng serve
```

The API listens on `https://localhost:5001`, the client on `http://localhost:4200`. The connection string points to SQL Server LocalDB.

The `dotnet ef` commands need the EF Core tool: `dotnet tool install --global dotnet-ef`.
