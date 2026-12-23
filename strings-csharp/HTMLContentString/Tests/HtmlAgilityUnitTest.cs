using HTMLContentString;

namespace Tests;

public class HtmlAgilityUnitTest(LocalPageServer server) : IClassFixture<LocalPageServer>
{
    [Fact]
    public async Task WhenGetHtmlAsString_ThenWholePageReturned()
    {
        var htmlAgility = new HtmlAgility();

        var html = await htmlAgility.GetHtmlAsStringAsync(server.Url);

        Assert.StartsWith("<!DOCTYPE html>", html);
        Assert.Contains("<title>Fruit Café</title>", html);
        Assert.Contains("<h1>Welcome to the Café</h1>", html);
    }

    [Fact]
    public void WhenGetList_ThenSuccess()
    {
        var html = @"<html lang=""en"">
                <head>
                    <meta charset=""UTF-8"">
                    <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
                    <title>Document</title>
                </head>
                <body>
                    <h1>Welcome</h1>
                    <div>Lorem ipsum dolor sit amet consectetur adipisicing elit.</div>
                    
                    <ul class=""list"">
                        <li>Apple</li>
                        <li>Orange</li>
                        <li>Salt &amp; Pepper</li>
                    </ul>
                </body>
                </html>";

        var htmlAgility = new HtmlAgility();
        var result = htmlAgility.GetList(html);
        
        Assert.Equal(["Apple", "Orange", "Salt & Pepper"], result);
    }

    [Fact]
    public async Task WhenGetTitleFromFile_ThenTitleReturned()
    {
        var path = Path.GetTempFileName();
        await File.WriteAllTextAsync(path, LocalPageServer.Page);

        var title = new HtmlAgility().GetTitleFromFile(path);
        File.Delete(path);

        Assert.Equal("Fruit Café", title);
    }
}
