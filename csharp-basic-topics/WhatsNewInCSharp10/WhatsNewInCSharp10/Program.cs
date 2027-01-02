// Record structs example
var start = new Position(0, 0);
var sameStart = new Position(0, 0);

Console.WriteLine(start == sameStart); // True

start.Row = 5;
Console.WriteLine(start); // Position { Row = 5, Column = 0 }

// Custom interpolated string handlers example
var attribute = "not awesome";

var processedMessage = ProcessMessage($"Code maze is {attribute}.");

Console.WriteLine(processedMessage); // Code maze is awesome.

string ProcessMessage(CustomInterpolatedStringHandler builder) => builder.GetFormattedText();

// Extended property patterns example
var route = new { Start = new Position(0, 0), End = new Position(5, 3) };

Console.WriteLine(route is { Start.Row: 0, End.Row: > 0 }); // True

// Struct improvements example
var maze = new Maze();
var defaultMaze = default(Maze);
var mazes = new Maze[3];

Console.WriteLine(maze.Size);        // 10
Console.WriteLine(defaultMaze.Size); // 0
Console.WriteLine(mazes[0].Size);    // 0

var biggerMaze = maze with { Size = 20 };

Console.WriteLine(biggerMaze.Size); // 20

// Lambda expression improvements
var lambda = [DebuggerStepThrough]() => "Hello world";

Console.WriteLine(lambda()); // Hello world

var choose = object (bool isNumber) => isNumber ? 1 : "one";

Console.WriteLine(choose(false)); // one

// Constant interpolated strings example
const string constantAttribute = "awesome";
const string constantMessage = $"Code maze is {constantAttribute}.";

Console.WriteLine(constantMessage); // Code maze is awesome.

// Sealing records ToString method example
var codeMazeArticleRepresentation = new CodeMazeArticle("Author", "Title", "Comment").ToString();

Console.WriteLine(codeMazeArticleRepresentation); // Author: Title

// Assignment and declaration in the same deconstruction example
var articles = (new Article("Author", "Title"), new CodeMazeArticle("Author", "Title", "Comment"));
var article = new Article("Another author", "Another title");

(article, CodeMazeArticle codeMazeArticle) = articles;

var areAuthorsEqual = article.Author == codeMazeArticle.Author;

Console.WriteLine(areAuthorsEqual); // True

// CallerArgumentExpression example
void Check(bool condition, [CallerArgumentExpression("condition")] string? expression = null)
    => Console.WriteLine($"{expression} is {condition}");

Check(article.Title.Length > 10); // article.Title.Length > 10 is False
