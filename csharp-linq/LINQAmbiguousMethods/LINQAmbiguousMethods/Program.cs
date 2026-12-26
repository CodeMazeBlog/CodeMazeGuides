var contextOption = new DbContextOptionsBuilder<BlogDbContext>()
    .UseInMemoryDatabase("BlogDb")
    .Options;

var blogDbContext = new BlogDbContext(contextOption);

// On EF Core 5 with System.Linq.Async 6, this line fails with CS0121.
// From EF Core 6 on, DbSet<T> no longer implements IAsyncEnumerable<T>, so it compiles.
var articles = blogDbContext.Articles.Where(x => x.Title == "Some Title");

var queryableArticles = ((IQueryable<Article>)blogDbContext.Articles).Where(x => x.Title == "Some Title");
var asyncEnumerableArticles = ((IAsyncEnumerable<Article>)blogDbContext.Articles).Where(x => x.Title == "Some Title");

queryableArticles = blogDbContext.Articles.AsQueryable().Where(x => x.Title == "Some Title");

// On .NET 10 and later, a reference to System.Linq.Async 6 makes this line fail with CS0121,
// because .NET now ships its own System.Linq.AsyncEnumerable class. This project uses the built-in one.
asyncEnumerableArticles = blogDbContext.Articles.AsAsyncEnumerable().Where(x => x.Title == "Some Title");