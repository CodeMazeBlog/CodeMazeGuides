using DependencyInjectionWithConstructorParameters;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.Configure<CowOptions>(builder.Configuration.GetSection("CowSettings"));
builder.Services.AddScoped<IDogSoundService, DogSoundService>();
builder.Services.AddScoped<IAnimalSoundService, AnimalSoundService>(
    serviceProvider => new AnimalSoundService(
        dogSoundService: serviceProvider.GetRequiredService<IDogSoundService>(),
        configuration: serviceProvider.GetRequiredService<IConfiguration>(),
        options: serviceProvider.GetRequiredService<IOptions<CowOptions>>(),
        sheepSound: "Baa"));

using var host = builder.Build();
using var scope = host.Services.CreateScope();

var service = scope.ServiceProvider.GetRequiredService<IAnimalSoundService>();
service.Play();