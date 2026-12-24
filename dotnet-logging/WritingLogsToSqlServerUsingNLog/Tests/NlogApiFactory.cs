using System.Xml.Linq;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Tests;

// Starts the API with its own nlog.config, in which only the database provider is replaced.
public class NlogApiFactory : WebApplicationFactory<Program>
{
    public NlogApiFactory()
    {
        var config = XDocument.Load(Path.Combine(AppContext.BaseDirectory, "nlog.config"));

        config.Descendants()
            .Single(element => element.Attribute("name")?.Value == "dbTarget")
            .SetAttributeValue("dbProvider", typeof(RecordingDbConnection).AssemblyQualifiedName);

        config.Save(Path.Combine(AppContext.BaseDirectory, "nlog.Testing.config"));

        Environment.SetEnvironmentVariable("ASPNETCORE_ENVIRONMENT", "Testing");
    }
}
