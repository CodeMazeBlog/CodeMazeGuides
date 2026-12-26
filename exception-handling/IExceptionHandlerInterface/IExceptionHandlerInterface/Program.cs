using IExceptionHandlerInterface.Middleware;
using IExceptionHandlerInterface.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<ILibraryService, LibraryService>();

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

var app = builder.Build();

app.UseExceptionHandler();

app.UseHttpsRedirection();

app.MapGet("/books", (ILibraryService libraryService) => libraryService.GetAllBooks());

app.MapGet("/books/get-by-author", () =>
{
    throw new NotImplementedException();
});

app.MapGet("/books/{id}", (int id, ILibraryService libraryService) =>
{
    var book = libraryService.GetById(id);

    if (book is null)
    {
        throw new BadHttpRequestException($"Book with Id {id} not found.");
    }

    return book;
});

app.Run();
