using Autofac;
using Autofac.Extensions.DependencyInjection;
using AutoFacImplementationWeb.Implementation;
using AutoFacImplementationWeb.Interface;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers().AddControllersAsServices();

builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());
builder.Host.ConfigureContainer<ContainerBuilder>(containerBuilder =>
{
    containerBuilder.RegisterType<PersonBusiness>().As<IPersonBusiness>();
    containerBuilder.RegisterType<StringBusiness>().As<IStringBusiness>();

    var controllersTypesInAssembly = typeof(Program).Assembly.GetExportedTypes()
        .Where(type => typeof(ControllerBase).IsAssignableFrom(type)).ToArray();
    containerBuilder.RegisterTypes(controllersTypesInAssembly).PropertiesAutowired();
});

var app = builder.Build();

app.MapControllers();

app.Run();
