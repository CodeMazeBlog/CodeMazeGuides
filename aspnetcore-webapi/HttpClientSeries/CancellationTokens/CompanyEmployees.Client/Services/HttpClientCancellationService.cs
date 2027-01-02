using CompanyEmployees.Client.DataTransferObjects;
using System.Text.Json;

namespace CompanyEmployees.Client.Services;

public class HttpClientCancellationService : IHttpClientServiceImplementation, IDisposable
{
    private static readonly HttpClient _httpClient = new HttpClient
    {
        BaseAddress = new Uri("https://localhost:5001/api/"),
        Timeout = new TimeSpan(0, 0, 30)
    };

    private readonly JsonSerializerOptions _options;
    private readonly CancellationTokenSource _cancellationTokenSource;

    public HttpClientCancellationService()
    {
        _options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        _cancellationTokenSource = new CancellationTokenSource();
    }

    public async Task Execute()
    {
        _cancellationTokenSource.CancelAfter(2000);

        await GetCompaniesAndCancel(_cancellationTokenSource.Token);
    }

    public async Task GetCompaniesAndCancel(CancellationToken token)
    {
        try
        {
            using (var response = await _httpClient.GetAsync("companies/slow",
                HttpCompletionOption.ResponseHeadersRead, token))
            {
                response.EnsureSuccessStatusCode();

                var stream = await response.Content.ReadAsStreamAsync(token);

                var companies = await JsonSerializer.DeserializeAsync<List<CompanyDto>>(stream, _options, token);

                foreach (var company in companies!)
                {
                    Console.WriteLine($"{company.Name}, {company.FullAddress}");
                }
            }
        }
        catch (OperationCanceledException ocex)
        {
            Console.WriteLine(ocex.Message);
        }
    }

    public void Dispose()
    {
        _cancellationTokenSource.Dispose();
    }
}
