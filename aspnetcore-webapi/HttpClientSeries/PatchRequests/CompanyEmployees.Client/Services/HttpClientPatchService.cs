using CompanyEmployees.Client.DataTransferObjects;
using Microsoft.AspNetCore.JsonPatch.SystemTextJson;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace CompanyEmployees.Client.Services;

public class HttpClientPatchService : IHttpClientServiceImplementation
{
    private static readonly HttpClient _httpClient = new HttpClient
    {
        BaseAddress = new Uri("https://localhost:5001/api/"),
        Timeout = new TimeSpan(0, 0, 30)
    };

    private readonly JsonSerializerOptions _options;

    public HttpClientPatchService()
    {
        _options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
    }

    public async Task Execute()
    {
        //await PatchEmployee();
        await PatchEmployeeWithHttpRequestMessage();

        await GetEmployee();
    }

    public async Task PatchEmployee()
    {
        var patchDoc = new JsonPatchDocument<EmployeeForUpdateDto>();
        patchDoc.Replace(e => e.Name, "Sam Raiden Updated");
        patchDoc.Remove(e => e.Age);

        var uri = "companies/C9D4C053-49B6-410C-BC78-2D54A9991870/employees/80ABBCA8-664D-4B20-B5DE-024705497D4A";
        var serializedDoc = JsonSerializer.Serialize(patchDoc);
        var requestContent = new StringContent(serializedDoc, Encoding.UTF8, "application/json-patch+json");

        var response = await _httpClient.PatchAsync(uri, requestContent);
        response.EnsureSuccessStatusCode();

        Console.WriteLine($"{(int)response.StatusCode} {response.StatusCode}");
    }

    public async Task PatchEmployeeWithHttpRequestMessage()
    {
        var patchDoc = new JsonPatchDocument<EmployeeForUpdateDto>();
        patchDoc.Replace(e => e.Name, "Sam Raiden");
        patchDoc.Add(e => e.Age, 28);

        var uri = "companies/C9D4C053-49B6-410C-BC78-2D54A9991870/employees/80ABBCA8-664D-4B20-B5DE-024705497D4A";
        var serializedDoc = JsonSerializer.Serialize(patchDoc);

        var request = new HttpRequestMessage(HttpMethod.Patch, uri);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        request.Content = new StringContent(serializedDoc, Encoding.UTF8);
        request.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json-patch+json");

        var response = await _httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();

        Console.WriteLine($"{(int)response.StatusCode} {response.StatusCode}");
    }

    public async Task GetEmployee()
    {
        var uri = "companies/C9D4C053-49B6-410C-BC78-2D54A9991870/employees/80ABBCA8-664D-4B20-B5DE-024705497D4A";
        var response = await _httpClient.GetAsync(uri);
        response.EnsureSuccessStatusCode();

        var content = await response.Content.ReadAsStringAsync();
        var employee = JsonSerializer.Deserialize<EmployeeForUpdateDto>(content, _options);

        Console.WriteLine($"{employee!.Name}, {employee.Age}, {employee.Position}");
    }
}
