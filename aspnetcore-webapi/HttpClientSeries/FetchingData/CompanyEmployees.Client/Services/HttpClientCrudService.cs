using CompanyEmployees.Client.DataTransferObjects;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Xml.Linq;
using System.Xml.Serialization;

namespace CompanyEmployees.Client.Services;

public class HttpClientCrudService : IHttpClientServiceImplementation
{
    private static readonly HttpClient _httpClient = new HttpClient
    {
        BaseAddress = new Uri("https://localhost:5001/api/"),
        Timeout = new TimeSpan(0, 0, 30)
    };

    private readonly JsonSerializerOptions _options;

    public HttpClientCrudService()
    {
        _options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
    }

    public async Task Execute()
    {
        //await GetCompanies();
        await GetCompaniesWithXMLHeader();
    }

    public async Task GetCompanies()
    {
        var response = await _httpClient.GetAsync("companies");
        response.EnsureSuccessStatusCode();

        var content = await response.Content.ReadAsStringAsync();
        var companies = JsonSerializer.Deserialize<List<CompanyDto>>(content, _options);

        foreach (var company in companies!)
        {
            Console.WriteLine($"{company.Name}, {company.FullAddress}");
        }
    }

    public async Task GetCompaniesWithXMLHeader()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "companies");
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("text/xml"));

        var response = await _httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();

        Console.WriteLine(response.Content.Headers.ContentType);

        var content = await response.Content.ReadAsStringAsync();

        var doc = XDocument.Parse(content);
        foreach (var element in doc.Descendants())
        {
            element.Attributes().Where(a => a.IsNamespaceDeclaration).Remove();
            element.Name = element.Name.LocalName;
        }

        var serializer = new XmlSerializer(typeof(List<CompanyDto>));
        var companies = (List<CompanyDto>?)serializer.Deserialize(new StringReader(doc.ToString()));

        foreach (var company in companies!)
        {
            Console.WriteLine($"{company.Name}, {company.FullAddress}");
        }
    }
}
