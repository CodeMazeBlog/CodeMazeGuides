using MockingIOptions.Configuration;
using MockingIOptions.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.Configure<DatabaseConfiguration>(
    builder.Configuration.GetSection("DatabaseConfiguration"));

builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddSingleton<OrderService>();

var app = builder.Build();

app.MapControllers();

app.Run();