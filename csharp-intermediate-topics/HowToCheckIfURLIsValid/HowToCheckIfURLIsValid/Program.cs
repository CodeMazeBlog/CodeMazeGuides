using BenchmarkDotNet.Running;
using HowToCheckIfURLIsValid;

if (args is ["--benchmark"])
{
    BenchmarkRunner.Run<Benchmarks>();
    return;
}

var url = "https://www.amazon.com";
var success = UrlValidator.ValidateUrlWithRegex(url);

Console.WriteLine($"The URL '{url}' is {(success ? "valid" : "invalid")}.");

var url2 = "ftp:////example.com///one?param=true";
success = UrlValidator.ValidateUrlWithRegex(url2);

Console.WriteLine($"The URL '{url2}' is {(success ? "valid" : "invalid")}.");

url = "https://api.facebook.com:443";
success = UrlValidator.ValidateUrlWithUriCreate(url, out _);

Console.WriteLine($"The URL '{url}' is {(success ? "valid" : "invalid")}.");

url2 = "ftp:///api.site.com?value=word1 word2";
success = UrlValidator.ValidateUrlWithUriCreate(url2, out _);

Console.WriteLine($"The URL '{url2}' is {(success ? "valid" : "invalid")}.");

url = "hello world";
success = UrlValidator.ValidateUrlWithUriCreate(url, out var uri);

Console.WriteLine($"The URL '{url}' is {(success ? "valid" : "invalid")}, absolute: {uri?.IsAbsoluteUri}.");

url = "https://api.facebook.com:443";
success = UrlValidator.ValidateWebUrlWithUriCreate(url);

Console.WriteLine($"The URL '{url}' is {(success ? "valid" : "invalid")}.");

url2 = "hello world";
success = UrlValidator.ValidateWebUrlWithUriCreate(url2);

Console.WriteLine($"The URL '{url2}' is {(success ? "valid" : "invalid")}.");

var url3 = "javascript:alert(1)";
success = UrlValidator.ValidateWebUrlWithUriCreate(url3);

Console.WriteLine($"The URL '{url3}' is {(success ? "valid" : "invalid")}.");

url = "https://site.company?q=search";
success = UrlValidator.ValidateUrlWithUriWellFormedString(url);

Console.WriteLine($"The URL '{url}' is {(success ? "valid" : "invalid")}.");

url2 = "ftp://api.site.com?value=word1 word2";
success = UrlValidator.ValidateUrlWithUriWellFormedString(url2);

Console.WriteLine($"The URL '{url2}' is {(success ? "valid" : "invalid")}.");

url = "https://example.com";
success = await UrlValidator.ValidateUrlWithHttpClient(url);

Console.WriteLine($"The URL '{url}' is {(success ? "valid" : "invalid")}.");

url2 = "https://www.example-nonexistent-url.com";
success = await UrlValidator.ValidateUrlWithHttpClient(url2);

Console.WriteLine($"The URL '{url2}' is {(success ? "valid" : "invalid")}.");