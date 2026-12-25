using HowToSolveTRequestCannotBeTypeParameter.Orders;
using HowToSolveTRequestCannotBeTypeParameter.PipelineBehaviour;
using MediatR;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddMediatR(config =>
{
    config.RegisterServicesFromAssemblyContaining<Program>();
    config.AddOpenBehavior(typeof(LoggingPipelineBehaviour<,>));
});

var app = builder.Build();

app.UseHttpsRedirection();

app.MapGet("/orders/{id}", (int id, ISender sender) => sender.Send(new GetOrderQuery(id)));
app.MapDelete("/orders/{id}", (int id, ISender sender) => sender.Send(new CancelOrderCommand(id)));

app.Run();
