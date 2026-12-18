using HtmlAgilityPack;
using Xunit;
using Xunit.Abstractions;

namespace Test;

public class HowToUseHtmlAgilityPackTests(ITestOutputHelper output)
{
    [Fact]
    public void WhenParsingHtmlFromString_ThenHtmlDocumentIsCreated()
    {
        var html = @"<!DOCTYPE html>
            <html>
            <body>
                <h1>Learn To Code in C#</h1>
                <p>Programming is really <i>easy</i>.</p>
            </body>
            </html>";

        var dom = new HtmlDocument();
        dom.LoadHtml(html);

        var documentHeader = dom.DocumentNode.SelectSingleNode("//h1");

        Assert.Equal("Learn To Code in C#", documentHeader?.InnerHtml);
    }

    [Fact]
    public void WhenParsingHtmlFromFile_ThenHtmlDocumentIsCreated()
    {
        var path = @"test.html";

        var doc = new HtmlDocument();
        doc.Load(path);

        var htmlHeader = doc.DocumentNode.SelectSingleNode("//h2");

        Assert.Equal("HTML Agility Pack", htmlHeader?.InnerHtml);
    }

    [Fact]
    public void WhenUsingSelectors_ThenNodesAreSelected()
    {
        var doc = new HtmlDocument();
        doc.Load("test.html");

        var nodes = doc.DocumentNode.SelectNodes("//li");

        Assert.NotNull(nodes);
        Assert.Equal("Parser", nodes[0].InnerHtml);
        Assert.Equal("Selectors", nodes[1].InnerHtml);
        Assert.Equal("DOM management", nodes[2].InnerHtml);

        // single slash: explicit path from the root
        var node = doc.DocumentNode.SelectSingleNode("/html/body/h2");

        Assert.Equal("HTML Agility Pack", node?.InnerHtml);

        // dot: relative to the current node
        var body = doc.DocumentNode.SelectSingleNode("/html/body");
        var listItems = body?.SelectNodes("./ul/li");

        Assert.Equal(3, listItems?.Count);

        // attribute selector
        var paragraph = doc.DocumentNode.SelectSingleNode("//p[@id='second']");

        Assert.Equal("HTML Agility Pack is a popular web scraping tool.", paragraph?.InnerHtml);

        // collections: XPath positions start at 1
        var firstParagraph = doc.DocumentNode.SelectSingleNode("//p[1]");
        var lastParagraph = doc.DocumentNode.SelectSingleNode("//p[last()]");

        Assert.Equal("Programming is really <i>easy</i>.", firstParagraph?.InnerHtml);
        Assert.Equal("Features:", lastParagraph?.InnerHtml);
    }

    [Fact]
    public void WhenAddingNode_ThenDomGetsUpdated()
    {
        var dom = new HtmlDocument();
        dom.Load("test.html");

        var list = dom.DocumentNode.SelectSingleNode("//ul")!;

        list.ChildNodes.Add(HtmlNode.CreateNode("<li>Added dynamically</li>"));

        Assert.Equal(4, list.Elements("li").Count());
        Assert.Equal("Added dynamically", list.LastChild?.InnerHtml);
        output.WriteLine(list.OuterHtml);
    }

    [Fact]
    public void WhenRemovingNode_ThenDomGetsUpdated()
    {
        var dom = new HtmlDocument();
        dom.Load("test.html");
        var list = dom.DocumentNode.SelectSingleNode("//ul")!;

        list.RemoveChild(list.SelectNodes("li")!.First());

        Assert.Equal(new[] { "Selectors", "DOM management" }, list.Elements("li").Select(li => li.InnerHtml));
        output.WriteLine(list.OuterHtml);
    }

    [Fact]
    public void WhenEditingNodes_ThenNodesAreUpdated()
    {
        var dom = new HtmlDocument();
        dom.Load("test.html");
        var list = dom.DocumentNode.SelectSingleNode("//ul")!;

        foreach (var node in list.ChildNodes.Where(x => x.Name == "li"))
        {
            node.InnerHtml = "List Item Text";
            node.Attributes.Append("class", "list-item");
        }

        Assert.All(list.Elements("li"), li =>
            Assert.Equal("<li class=\"list-item\">List Item Text</li>", li.OuterHtml));
        output.WriteLine(list.OuterHtml);
    }

    [Fact]
    public void WhenWritingOutHtml_ThenWritesToDiskFile()
    {
        var dom = new HtmlDocument();
        dom.Load("test.html");

        using var textWriter = File.CreateText("test_out.html");
        dom.Save(textWriter);

        Assert.True(File.Exists("test_out.html"));
    }

    [Fact]
    public void WhenWritingOutNodeContent_ThenWritesToDiskFile()
    {
        var dom = new HtmlDocument();
        dom.Load("test.html");
        var list = dom.DocumentNode.SelectSingleNode("//ul")!;

        using (var textWriter = File.CreateText("list.html"))
        {
            list.WriteTo(textWriter);
        }

        using (var textWriter = File.CreateText("items_only.html"))
        {
            list.WriteContentTo(textWriter);
        }

        Assert.StartsWith("<ul>", File.ReadAllText("list.html"));
        Assert.DoesNotContain("<ul>", File.ReadAllText("items_only.html"));
        output.WriteLine("[list.html]" + File.ReadAllText("list.html") + "[end]");
        output.WriteLine("[items_only.html]" + File.ReadAllText("items_only.html") + "[end]");
    }

    [Fact]
    public void WhenTraversingDocument_ThenAllNodesVisited()
    {
        var dom = new HtmlDocument();
        dom.Load("test.html");

        var toc = new List<HtmlNode>();
        var headerTags = new string[] { "h1", "h2", "h3", "h4", "h5", "h6" };

        void VisitNodesRecursively(HtmlNode node)
        {
            if (headerTags.Contains(node.Name))
                toc.Add(node);

            foreach (var child in node.ChildNodes)
                VisitNodesRecursively(child);
        }

        VisitNodesRecursively(dom.DocumentNode);

        Assert.Equal(2, toc.Count);
        Assert.Contains(toc, x => x.Name == "h1" && x.InnerText == "Learn To Code in C#");
        Assert.Contains(toc, x => x.Name == "h2" && x.InnerText == "HTML Agility Pack");
    }

    [Fact]
    public void WhenDescendantNodes_ThenFlatListOfNodesReturned()
    {
        var dom = new HtmlDocument();
        dom.Load("test.html");

        var groups = dom.DocumentNode.DescendantsAndSelf()
            .Where(n => !n.Name.StartsWith("#"))
            .GroupBy(n => n.Name);

        foreach (var group in groups)
            output.WriteLine($"Tag '{group.Key}' found {group.Count()} times.");

        Assert.Contains(groups, x => x.Key == "html" && x.Count() == 1);
        Assert.Contains(groups, x => x.Key == "body" && x.Count() == 1);
        Assert.Contains(groups, x => x.Key == "h1" && x.Count() == 1);
        Assert.Contains(groups, x => x.Key == "p" && x.Count() == 3);
        Assert.Contains(groups, x => x.Key == "i" && x.Count() == 1);
        Assert.Contains(groups, x => x.Key == "h2" && x.Count() == 1);
        Assert.Contains(groups, x => x.Key == "ul" && x.Count() == 1);
        Assert.Contains(groups, x => x.Key == "li" && x.Count() == 3);
    }

    private const string AdsHtml = """
        <div id="content">
            <p>Keep this paragraph.</p>
            <div class="ad banner">Buy now!</div>
            <div class="shadow">Keep me too.</div>
            <div class="ad">Another ad</div>
        </div>
        """;

    [Fact]
    public void WhenRemovingNodesByClass_ThenOnlyThoseNodesAreRemoved()
    {
        var doc = new HtmlDocument();
        doc.LoadHtml(AdsHtml);

        var ads = doc.DocumentNode.Descendants("div")
            .Where(n => n.HasClass("ad"))
            .ToList();

        foreach (var ad in ads)
            ad.Remove();

        Assert.DoesNotContain(doc.DocumentNode.Descendants(), n => n.HasClass("ad"));
        Assert.Contains("Keep me too.", doc.DocumentNode.InnerText);
    }

    [Fact]
    public void WhenRemovingWhileEnumerating_ThenThrows()
    {
        var doc = new HtmlDocument();
        doc.LoadHtml(AdsHtml);

        var ex = Assert.Throws<InvalidOperationException>(() =>
        {
            foreach (var ad in doc.DocumentNode.Descendants("div").Where(n => n.HasClass("ad")))
                ad.Remove();
        });

        Assert.Equal("Collection was modified; enumeration operation may not execute.", ex.Message);
    }

    [Fact]
    public void WhenSelectingByClassWithXPath_ThenContainsAlsoMatchesPartialNames()
    {
        var doc = new HtmlDocument();
        doc.LoadHtml(AdsHtml);

        var loose = doc.DocumentNode.SelectNodes("//div[contains(@class, 'ad')]");
        var exact = doc.DocumentNode.SelectNodes(
            "//div[contains(concat(' ', normalize-space(@class), ' '), ' ad ')]");

        Assert.Equal(3, loose?.Count);
        Assert.Equal(2, exact?.Count);
    }

    [Fact]
    public void WhenNothingMatches_ThenSelectNodesReturnsNull()
    {
        var doc = new HtmlDocument();
        doc.LoadHtml(AdsHtml);

        Assert.Null(doc.DocumentNode.SelectNodes("//table"));
        Assert.Empty(doc.DocumentNode.Descendants("table"));
    }
}
