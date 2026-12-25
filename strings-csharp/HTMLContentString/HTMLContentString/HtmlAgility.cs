using HtmlAgilityPack;

namespace HTMLContentString;

public class HtmlAgility
{
    public async Task<string> GetHtmlAsStringAsync(string url)
    {
        var web = new HtmlWeb();
        var doc = await web.LoadFromWebAsync(url);

        return doc.DocumentNode.OuterHtml;
    }

    public List<string> GetList(string htmlContent)
    {
        var doc = new HtmlDocument();
        doc.LoadHtml(htmlContent);

        var nodes = doc.DocumentNode.SelectNodes("//ul[@class='list']/li");
        var result = new List<string>();

        if (nodes != null)
        {
            foreach (var node in nodes)
            {
                result.Add(HtmlEntity.DeEntitize(node.InnerText));
            }
        }

        return result;
    }

    public string GetTitleFromFile(string path)
    {
        var doc = new HtmlDocument();
        doc.Load(path);

        return doc.DocumentNode.SelectSingleNode("//title")?.InnerText ?? "";
    }
}
