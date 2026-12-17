using BenchmarkDotNet.Attributes;
using UpdateItemInListCSharp.Models;

namespace UpdateItemInListCSharp;

[InProcess]
[MemoryDiagnoser(true)]
[Orderer(BenchmarkDotNet.Order.SummaryOrderPolicy.FastestToSlowest)]
[RankColumn]
public class BenchmarkTester
{
    private Library _library = null!;
    private Book _newBook = null!;

    [GlobalSetup]
    public void GlobalSetup()
    {
        _library = new Library();
        var book = _library.Books.First();
        _newBook = new Book(book.Title, book.Author, book.ISBN, book.IsCheckedOut);
    }

    [Benchmark]
    public bool CheckoutBookUsingFind()
    {
        _library.CheckoutBookUsingFind("978-0439708180");
        return _library.Books[0].IsCheckedOut;
    }

    [Benchmark]
    public bool CheckoutBookUsingFindIndex()
    {
        _library.CheckoutBookUsingFindIndex("978-0439708180");
        return _library.Books[0].IsCheckedOut;
    }

    [Benchmark]
    public bool CheckoutBookUsingFirstOrDefault()
    {
        _library.CheckoutBookUsingFirstOrDefault("978-0439708180");
        return _library.Books[0].IsCheckedOut;
    }

    [Benchmark]
    public bool CheckoutBookUsingForeach()
    {
        _library.CheckoutBookUsingForeach("978-0439708180");
        return _library.Books[0].IsCheckedOut;
    }

    [Benchmark]
    public bool CheckoutBookUsingIndexOf()
    {
        _library.CheckoutBookUsingIndexOf(_newBook);
        return _library.Books[0].IsCheckedOut;
    }

    [Benchmark]
    public bool CheckoutBookUsingSingleOrDefault()
    {
        _library.CheckoutBookUsingSingleOrDefault("978-0439708180");
        return _library.Books[0].IsCheckedOut;
    }
}
