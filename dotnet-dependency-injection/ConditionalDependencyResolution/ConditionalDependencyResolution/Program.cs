using ConditionalDependencyResolution.Message;

var serviceProvider = Helper.CreateServiceProvider();

serviceProvider.GetRequiredService<IMessageService>()
    .Send("A sample message.");
