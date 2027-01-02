using Lucene.Net.Analysis;
using Lucene.Net.Analysis.Standard;
using Lucene.Net.Documents;
using Lucene.Net.Index;
using Lucene.Net.QueryParsers.Classic;
using Lucene.Net.Search;
using Lucene.Net.Store;
using Lucene.Net.Util;

namespace Lucene.NetBasicExample;

public class SearchEngine : IDisposable
{
    private const LuceneVersion Lv = LuceneVersion.LUCENE_48;

    private readonly Analyzer _analyzer = new StandardAnalyzer(Lv);
    private readonly RAMDirectory _directory = new();
    private readonly IndexWriter _writer;
    private string _personGuidToBeUpdated = string.Empty;

    public SearchEngine()
    {
        var config = new IndexWriterConfig(Lv, _analyzer);
        _writer = new IndexWriter(_directory, config);
    }

    public void Dispose()
    {
        _writer.Dispose();
        _directory.Dispose();
        _analyzer.Dispose();
    }

    public static List<Person> GetData() =>
    [
        new(Guid.NewGuid().ToString(), "Fred", "George", "Herb", "A tall thin man."),
        new(Guid.NewGuid().ToString(), "Frank", "Ed", "Stevens", "A short fat man."),
        new(Guid.NewGuid().ToString(), "Alfred", "Edward", "Stewart", "A medium average man."),
        new(Guid.NewGuid().ToString(), "Joe", "Rand", "Smith", "A very tall large man."),
        new(Guid.NewGuid().ToString(), "Abigal", "Elizabeth", "Spear", "A tall thin woman."),
        new(Guid.NewGuid().ToString(), "Michael", "Rose", "Garcia", "A small average woman."),
        new(Guid.NewGuid().ToString(), "Deborah", "Jordan", "Davis", "A tall large woman."),
        new(Guid.NewGuid().ToString(), "Bertha", "Madison", "Jones", "A short fat woman."),
        new(Guid.NewGuid().ToString(), "Clint", "Johnny", "Williams", "A very tiny boy."),
        new(Guid.NewGuid().ToString(), "Susan", "Michele", "Brown", "A very tiny girl.")
    ];

    public void Index()
    {
        var guidField = new StringField("GUID", "", Field.Store.YES);
        var fNameField = new TextField("FirstName", "", Field.Store.YES);
        var mNameField = new TextField("MiddleName", "", Field.Store.YES);
        var lNameField = new TextField("LastName", "", Field.Store.YES);
        var descriptionField = new TextField("Description", "", Field.Store.YES);

        var d = new Document()
        {
            guidField,
            fNameField,
            mNameField,
            lNameField,
            descriptionField
        };

        foreach (Person person in GetData())
        {
            guidField.SetStringValue(person.GUID);
            fNameField.SetStringValue(person.FirstName);
            mNameField.SetStringValue(person.MiddleName);
            lNameField.SetStringValue(person.LastName);
            descriptionField.SetStringValue(person.Description);

            _writer.AddDocument(d);
        }

        _writer.Commit();
    }

    public void AddToIndex()
    {
        _personGuidToBeUpdated = Guid.NewGuid().ToString();

        var d = new Document()
        {
            new StringField("GUID", _personGuidToBeUpdated, Field.Store.YES),
            new TextField("FirstName", "AddedFirstName", Field.Store.YES),
            new TextField("MiddleName", "AddedMiddleName", Field.Store.YES),
            new TextField("LastName", "AddedLastName", Field.Store.YES),
            new TextField("Description", "Added Description", Field.Store.YES)
        };

        _writer.AddDocument(d);
        _writer.Commit();
    }

    public void ChangeInIndex()
    {
        var d = new Document()
        {
            new StringField("GUID", _personGuidToBeUpdated, Field.Store.YES),
            new TextField("FirstName", "UpdatedFirstName", Field.Store.YES),
            new TextField("MiddleName", "UpdatedMiddleName", Field.Store.YES),
            new TextField("LastName", "UpdatedLastName", Field.Store.YES),
            new TextField("Description", "Updated Description", Field.Store.YES)
        };

        _writer.UpdateDocument(new Term("GUID", _personGuidToBeUpdated), d);
        _writer.Commit();
    }

    public void DeleteFromIndex()
    {
        _writer.DeleteDocuments(new Term("GUID", _personGuidToBeUpdated));
        _writer.Commit();
    }

    public List<string> Search(string input)
    {
        using var dirReader = DirectoryReader.Open(_directory);
        var searcher = new IndexSearcher(dirReader);

        string[] fnames = ["FirstName", "MiddleName", "LastName", "Description"];
        var multiFieldQP = new MultiFieldQueryParser(Lv, fnames, _analyzer);
        Query query = ParseInput(multiFieldQP, input.Trim());

        ScoreDoc[] docs = searcher.Search(query, 1000).ScoreDocs;

        return ReadResults(searcher, docs);
    }

    private static List<string> ReadResults(IndexSearcher searcher, ScoreDoc[] docs)
    {
        var results = new List<string>();

        foreach (ScoreDoc scoreDoc in docs)
        {
            Document d = searcher.Doc(scoreDoc.Doc);
            string guid = d.Get("GUID");
            string firstname = d.Get("FirstName");
            string middlename = d.Get("MiddleName");
            string lastname = d.Get("LastName");
            string description = d.Get("Description");

            results.Add($"{guid} {firstname} {middlename} {lastname} {description}");
        }

        return results;
    }

    private static Query ParseInput(QueryParser parser, string input)
    {
        try
        {
            return parser.Parse(input);
        }
        catch (Exception ex) when (ex is ParseException or ArgumentException)
        {
            var plainText = QueryParserBase.Escape(input).ToLowerInvariant();

            return parser.Parse(plainText);
        }
    }

    public void ShowReaderSnapshot()
    {
        var reader = DirectoryReader.Open(_directory);
        Console.WriteLine($"Before adding: {reader.NumDocs}");

        AddToIndex();
        Console.WriteLine($"After the commit: {reader.NumDocs}");

        var newReader = DirectoryReader.OpenIfChanged(reader);
        if (newReader is not null)
        {
            reader.Dispose();
            reader = newReader;
        }

        Console.WriteLine($"After OpenIfChanged(): {reader.NumDocs}");
        reader.Dispose();
    }
}
