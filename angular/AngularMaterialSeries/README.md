# Angular Material Series

The Angular Material client for the `AccountOwner` API, one folder per article in reading order.
Each folder is the previous folder plus that article's work, so a reader can start anywhere and
diff forward.

| # | Folder | Article |
|---|---|---|
| 1 | [`GettingStarted`](GettingStarted) | [Getting Started With Angular Material](https://code-maze.com/get-started-angular-material/) |
| 2 | [`NavigationMenu`](NavigationMenu) | [Angular Material Navigation Menu With a Responsive Navbar](https://code-maze.com/angular-material-navigation/) |
| 3 | [`MaterialTable`](MaterialTable) | [Angular Material Table With Filtering, Sorting, and Paging](https://code-maze.com/angular-material-table/) |
| 4 | [`ErrorAndDetailsPages`](ErrorAndDetailsPages) | [Angular Material Error Page and Details Page Tutorial](https://code-maze.com/angular-material-error-details-pages/) |
| 5 | [`FormValidation`](FormValidation) | [Angular Material Form Validation and Datepicker Example](https://code-maze.com/angular-material-form-validation/) |

`FormValidation` is the final state. The Update and Delete buttons of the owner list have no page
in this series: [`AngularSeries/PutRequests`](../AngularSeries/PutRequests) and
[`AngularSeries/DeleteRequests`](../AngularSeries/DeleteRequests) show the requests behind them.

## Versions

Every folder is the same Angular 22 workspace, and every folder commits its `package-lock.json`.

| | Version |
|---|---|
| Node | 24 |
| Angular | 22.3.4 |
| Angular CLI | 22.3.2 |
| Angular Material and CDK | 22.3.5 |
| TypeScript | 6.0.3 |
| RxJS | 7.8.2 |

The components are standalone, change detection is zoneless and `OnPush`, as the CLI generates it.
A value that arrives over HTTP or changes in a timer is held in a signal; the table gets its rows
through `MatTableDataSource`, which tells the table about new data itself.

## Running one part on its own

```bash
cd FormValidation      # or any other folder
npm ci
npm start              # ng serve on http://localhost:4200
```

`npm run build` makes the production build in `dist/`, `npm test` runs the unit tests.

## The back end

Parts 3 to 5 call the Web API from the Basic Web API series. Create the database with
[`aspnetcore-webapi/BasicWebApiSeries/Database/init.sql`](../../aspnetcore-webapi/BasicWebApiSeries/Database),
then start
[`UsingRepositoryForWriteRequests`](../../aspnetcore-webapi/BasicWebApiSeries/UsingRepositoryForWriteRequests)
with the `http` profile:

```bash
cd ../../aspnetcore-webapi/BasicWebApiSeries/UsingRepositoryForWriteRequests/AccountOwnerServer
dotnet run --launch-profile http
```

It listens on `http://localhost:5000`, the address in `src/environments/environment.development.ts`.
