using HtmlAgilityPack;
using OpenQA.Selenium.Chrome;
using Xunit;

namespace Test;

// Every test here reaches the network or starts a browser.
// CI skips them: its filter is FullyQualifiedName!~Live.
public class HowToUseHtmlAgilityPackLiveTests
{
    [Fact]
    public void WhenParsingHtmlFromUrl_ThenHtmlDocumentIsCreated()
    {
        var url = @"https://code-maze.com/";

        var web = new HtmlWeb();
        var htmlDoc = web.Load(url);

        var node = htmlDoc.DocumentNode.SelectSingleNode("//head/title");

        Assert.Equal("Code Maze - C#, .NET and Web Development Tutorials", node?.InnerHtml);
    }

    [Fact]
    public async Task WhenParsingHtmlFromUrlAsync_ThenHtmlDocumentIsCreated()
    {
        var url = @"https://code-maze.com/";

        var web = new HtmlWeb();
        var htmlDoc = await web.LoadFromWebAsync(url);

        var node = htmlDoc.DocumentNode.SelectSingleNode("//head/title");

        Assert.Equal("Code Maze - C#, .NET and Web Development Tutorials", node?.InnerHtml);
    }

    [Fact]
    public void WhenGettingHtmlUsingSelenium_ThenCanAccessDynamicContent()
    {
        var options = new ChromeOptions();
        options.AddArgument("--headless=new");

        using var driver = new ChromeDriver(options);
        driver.Navigate().GoToUrl("https://code-maze.com/");

        var doc = new HtmlDocument();
        doc.LoadHtml(driver.PageSource);

        var node = doc.DocumentNode.SelectSingleNode("//head/title");

        Assert.Equal("Code Maze - C#, .NET and Web Development Tutorials", node?.InnerHtml);
    }
}
