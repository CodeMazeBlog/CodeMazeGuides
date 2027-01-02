namespace StartupClassConfiguration;

public class Startup
{
    private readonly IConfiguration _configuration;
    private readonly IWebHostEnvironment _environment;

    public Startup(IConfiguration configuration, IWebHostEnvironment environment)
    {
        _configuration = configuration;
        _environment = environment;
    }

    public void ConfigureServices(IServiceCollection services)
    {
        var baseUrl = _configuration["WeatherApi:BaseUrl"]
            ?? throw new InvalidOperationException("The setting 'WeatherApi:BaseUrl' is missing.");

        services.AddHttpClient("WeatherApi", client => client.BaseAddress = new Uri(baseUrl));
        services.AddControllers();
    }

    public void Configure(IApplicationBuilder app)
    {
        if (_environment.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
        }

        app.UseRouting();
        app.UseEndpoints(endpoints => endpoints.MapControllers());
    }
}
