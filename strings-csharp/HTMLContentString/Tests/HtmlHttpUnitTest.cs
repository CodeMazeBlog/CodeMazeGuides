using System.Net;
using HTMLContentString;
using Moq;
using Moq.Protected;

namespace Tests;

public class HtmlHttpUnitTest
{
    [Fact]
    public async Task WhenGetHtmlAsString_ThenStringResult()
    {
        var expected = "Expected HTML as a string response";
        var mockFactory = new Mock<IHttpClientFactory>();
        var mockMessageHandler = new Mock<HttpMessageHandler>();
        
        mockMessageHandler.Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync", ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent(expected)
            });

        var httpClient = new HttpClient(mockMessageHandler.Object);

        mockFactory.Setup(_ => _.CreateClient(It.IsAny<string>())).Returns(httpClient);
        
        var url = "https://www.wikipedia.org/";
        var http = new HtmlHttp(mockFactory.Object);
        var html = await http.GetHtmlAsStringAsync(url);
        
        Assert.Equal(expected, html);
    }

    [Fact]
    public async Task WhenPageIsMissing_ThenThrowsHttpRequestException()
    {
        var mockFactory = new Mock<IHttpClientFactory>();
        var mockMessageHandler = new Mock<HttpMessageHandler>();

        mockMessageHandler.Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync", ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.NotFound));

        mockFactory.Setup(_ => _.CreateClient(It.IsAny<string>())).Returns(new HttpClient(mockMessageHandler.Object));

        var http = new HtmlHttp(mockFactory.Object);

        await Assert.ThrowsAsync<HttpRequestException>(() => http.GetHtmlAsStringAsync("https://www.wikipedia.org/missing"));
    }
}
