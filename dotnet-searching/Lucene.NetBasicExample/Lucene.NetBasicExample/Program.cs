using Lucene.NetBasicExample;

using var searchEngine = new SearchEngine();

Console.WriteLine("Beginning Index");
searchEngine.Index();
Console.WriteLine("Completed Index");

Console.WriteLine("Beginning Index Update");
searchEngine.AddToIndex();
searchEngine.ChangeInIndex();
searchEngine.DeleteFromIndex();
Console.WriteLine("Completed Index Update");

searchEngine.ShowReaderSnapshot();

while (true)
{
    Console.WriteLine($"{Environment.NewLine}Enter Search Criteria or Just Press Enter to End Program:");
    var input = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(input))
    {
        break;
    }

    foreach (var result in searchEngine.Search(input))
    {
        Console.WriteLine(result);
    }
}
