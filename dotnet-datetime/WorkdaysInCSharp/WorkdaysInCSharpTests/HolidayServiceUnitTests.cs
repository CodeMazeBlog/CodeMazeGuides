using System.Net;
using System.Text;

namespace WorkdaysInCSharpTests;

[TestClass]
public class HolidayServiceUnitTests
{
    [TestMethod]
    public async Task GivenTwoYears_WhenGetHolidaysAsyncInvoked_ThenVerifyBothYearsAreLoadedAsync()
    {
        var handler = new StubHandler();
        var service = new HolidayService(new HttpClient(handler));

        var holidays = await service.GetHolidaysAsync(2028, 2029, "US");

        Assert.IsTrue(holidays.SetEquals([new(2028, 12, 25), new(2029, 1, 1)]));
        CollectionAssert.AreEqual(
            new[] { "/api/v4/Holidays/US/2028", "/api/v4/Holidays/US/2029" }, handler.RequestedPaths);
    }

    [TestMethod]
    public async Task GivenUnsupportedYear_WhenGetHolidaysAsyncInvoked_ThenVerifyHttpRequestExceptionAsync()
    {
        var service = new HolidayService(new HttpClient(new StubHandler()));

        var exception = await Assert.ThrowsExactlyAsync<HttpRequestException>(
            () => service.GetHolidaysAsync(2024, 2024, "US"));

        Assert.AreEqual(HttpStatusCode.BadRequest, exception.StatusCode);
    }

    private sealed class StubHandler : HttpMessageHandler
    {
        private static readonly Dictionary<string, string> _responses = new()
        {
            ["/api/v4/Holidays/US/2028"] = """
                [
                  {"date":"2028-04-14","name":"Good Friday","countryCode":"US","nationalHoliday":false,"subdivisionCodes":["US-CT","US-TX"],"holidayTypes":["Public"]},
                  {"date":"2028-10-09","name":"Columbus Day","countryCode":"US","nationalHoliday":true,"subdivisionCodes":null,"holidayTypes":["Bank"]},
                  {"date":"2028-12-25","name":"Christmas Day","countryCode":"US","nationalHoliday":true,"subdivisionCodes":null,"holidayTypes":["Public","Bank"]}
                ]
                """,
            ["/api/v4/Holidays/US/2029"] = """
                [
                  {"date":"2029-01-01","name":"New Year's Day","countryCode":"US","nationalHoliday":true,"subdivisionCodes":null,"holidayTypes":["Public","Bank"]}
                ]
                """
        };

        public List<string> RequestedPaths { get; } = [];

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var path = request.RequestUri!.AbsolutePath;
            RequestedPaths.Add(path);

            var response = _responses.TryGetValue(path, out var json)
                ? new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(json, Encoding.UTF8, "application/json") }
                : new HttpResponseMessage(HttpStatusCode.BadRequest);

            return Task.FromResult(response);
        }
    }
}
