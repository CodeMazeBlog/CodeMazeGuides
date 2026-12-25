using CompanyEmployees.Client.DataTransferObjects;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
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
        //await GetCompaniesWithXMLHeader();

        //var companyId = await CreateCompany();
        //await UpdateCompany(companyId);
        //await GetCompanies();
        //await DeleteCompany(companyId);

        //var companyId = await CreateCompanyWithHttpRequestMessage();
        //await UpdateCompanyWithHttpRequestMessage(companyId);
        //await GetCompanies();
        //await DeleteCompanyWithHttpRequestMessage(companyId);

        await GetNonExistentCompany();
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

    public async Task<Guid> CreateCompany()
    {
        var companyForCreation = new CompanyForCreationDto
        {
            Name = "Eagle IT Ltd.",
            Country = "USA",
            Address = "Eagle IT Street 289"
        };

        var company = JsonSerializer.Serialize(companyForCreation);

        var requestContent = new StringContent(company, Encoding.UTF8, "application/json");

        var response = await _httpClient.PostAsync("companies", requestContent);
        response.EnsureSuccessStatusCode();

        var content = await response.Content.ReadAsStringAsync();
        var createdCompany = JsonSerializer.Deserialize<CompanyDto>(content, _options);

        Console.WriteLine($"{(int)response.StatusCode} {response.StatusCode}: {createdCompany!.Name}, {createdCompany.FullAddress}");

        return createdCompany.Id;
    }

    public async Task<Guid> CreateCompanyWithHttpRequestMessage()
    {
        var companyForCreation = new CompanyForCreationDto
        {
            Name = "Hawk IT Ltd.",
            Country = "USA",
            Address = "Hawk IT Street 365"
        };

        var company = JsonSerializer.Serialize(companyForCreation);

        var request = new HttpRequestMessage(HttpMethod.Post, "companies");
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        request.Content = new StringContent(company, Encoding.UTF8);
        request.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

        var response = await _httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();

        var content = await response.Content.ReadAsStringAsync();
        var createdCompany = JsonSerializer.Deserialize<CompanyDto>(content, _options);

        Console.WriteLine($"{(int)response.StatusCode} {response.StatusCode}: {createdCompany!.Name}, {createdCompany.FullAddress}");

        return createdCompany.Id;
    }

    public async Task UpdateCompany(Guid companyId)
    {
        var updatedCompany = new CompanyForUpdateDto
        {
            Name = "Eagle IT Ltd.",
            Country = "USA",
            Address = "Eagle IT Street 289 Updated"
        };

        var company = JsonSerializer.Serialize(updatedCompany);

        var requestContent = new StringContent(company, Encoding.UTF8, "application/json");

        var uri = $"companies/{companyId}";
        var response = await _httpClient.PutAsync(uri, requestContent);
        response.EnsureSuccessStatusCode();

        Console.WriteLine($"{(int)response.StatusCode} {response.StatusCode}");
    }

    public async Task UpdateCompanyWithHttpRequestMessage(Guid companyId)
    {
        var updatedCompany = new CompanyForUpdateDto
        {
            Name = "Hawk IT Ltd.",
            Country = "USA",
            Address = "Hawk IT Street 365 Updated"
        };

        var company = JsonSerializer.Serialize(updatedCompany);

        var uri = $"companies/{companyId}";
        var request = new HttpRequestMessage(HttpMethod.Put, uri);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        request.Content = new StringContent(company, Encoding.UTF8);
        request.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

        var response = await _httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();

        Console.WriteLine($"{(int)response.StatusCode} {response.StatusCode}");
    }

    public async Task DeleteCompany(Guid companyId)
    {
        var uri = $"companies/{companyId}";

        var response = await _httpClient.DeleteAsync(uri);
        response.EnsureSuccessStatusCode();

        Console.WriteLine($"{(int)response.StatusCode} {response.StatusCode}");
    }

    public async Task DeleteCompanyWithHttpRequestMessage(Guid companyId)
    {
        var uri = $"companies/{companyId}";
        var request = new HttpRequestMessage(HttpMethod.Delete, uri);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        var response = await _httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();

        Console.WriteLine($"{(int)response.StatusCode} {response.StatusCode}");
    }

    public async Task GetNonExistentCompany()
    {
        var uri = "companies/F8088E81-7EFA-4E49-F824-08D8C38D155C";

        using (var response = await _httpClient.GetAsync(uri, HttpCompletionOption.ResponseHeadersRead))
        {
            if (!response.IsSuccessStatusCode)
            {
                if (response.StatusCode.Equals(HttpStatusCode.NotFound))
                {
                    Console.WriteLine("The company you are searching for couldn't be found.");
                    return;
                }

                response.EnsureSuccessStatusCode();
            }

            var stream = await response.Content.ReadAsStreamAsync();

            var company = await JsonSerializer.DeserializeAsync<CompanyDto>(stream, _options);

            Console.WriteLine($"{company!.Name}, {company.FullAddress}");
        }
    }
}
