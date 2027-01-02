using System.Net.Http.Headers;
using System.Net.Http.Json;
using CompanyEmployees.Entities.DataTransferObjects;

namespace CompanyEmployees.Tests;

public static class ClientExtensions
{
    public static Task<HttpResponseMessage> LoginAsync(this HttpClient client, string email, string password) =>
        client.PostAsJsonAsync("api/accounts/login", new { email, password });

    public static async Task<AuthResponseDto> ReadAuthAsync(this HttpResponseMessage response) =>
        (await response.Content.ReadFromJsonAsync<AuthResponseDto>())!;

    public static void UseToken(this HttpClient client, string? token) =>
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
}
