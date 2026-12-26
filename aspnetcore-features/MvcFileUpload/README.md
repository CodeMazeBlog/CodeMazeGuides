# File Upload in ASP.NET Core MVC

The sample application for the article [File Upload in ASP.NET Core MVC](https://code-maze.com/file-upload-aspnetcore-mvc/), part of our ASP.NET Core MVC series.

The form on the home page uploads `.jpg`, `.png` and `.pdf` files of up to 2 MB each. The application stores them under random names in the `UploadedFiles` folder, next to the `FileUpload` project.

```bash
cd FileUpload
dotnet run --launch-profile https
```

Run the tests from this folder:

```bash
dotnet test
```
