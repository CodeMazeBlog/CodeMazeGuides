# External Google Login with ASP.NET Core Identity

An MVC application on .NET 11 that logs users in with a Google account.

## Run it

1. Create an OAuth client for a web application in the Google Auth Platform and add `https://localhost:5001/signin-google` as an authorized redirect URI.
2. Store both values with user secrets, from the `IdentityByExamples` folder:

   ```
   dotnet user-secrets set "Authentication:Google:ClientId" "<your client ID>"
   dotnet user-secrets set "Authentication:Google:ClientSecret" "<your client secret>"
   ```

3. Start the application with `dotnet run` and open `https://localhost:5001/Account/Login`.

The application also starts without your own client ID, because `appsettings.json` holds placeholders. In that case, Google shows an error page after you click the `google` button.

## Try both cases

Log in with any Google account to see how a new user is created.

To see the login of an existing user, set `SeedUser:Email` in `appsettings.Development.json` to the email address of your Google account before you start the application. The form then asks for the password that is stored next to it.

The users live in memory, so they are gone after a restart.

## Tests

`dotnet test` runs the real Google handler against a fake back channel. No request leaves the test process.
