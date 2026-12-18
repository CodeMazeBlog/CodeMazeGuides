using Exceptionless;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.AddExceptionless();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseExceptionHandler();
app.UseExceptionless();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
