using Autofac;
using AutofacConsoleApplication;

static IContainer BuildContainer()
{
    var builder = new ContainerBuilder();
    builder.RegisterType<PersonBusiness>().As<IPersonBusiness>();

    return builder.Build();
}

using var container = BuildContainer();
using var scope = container.BeginLifetimeScope();

var personBusiness = scope.Resolve<IPersonBusiness>();
var personList = personBusiness.GetPersonList();

foreach (var person in personList)
{
    Console.WriteLine(person);
}
