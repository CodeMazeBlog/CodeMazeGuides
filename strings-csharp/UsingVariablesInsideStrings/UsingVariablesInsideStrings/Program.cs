using UsingVariablesInsideStrings;

// Concatenation
var myNumber = 5;
var myText = "My number is " + myNumber + " but I can count way more";
Console.WriteLine(myText);

var number = new MyClass(3);
var numberText1 = "My number is " + number;
var numberText2 = "My number is " + number.ToString();
Console.WriteLine(numberText1);
Console.WriteLine(numberText2);

// string.Format()
var apples = 10;
var bananas = 6;
var formattedText = string.Format("I have {0} apples, {1} bananas and {2} pears", apples, bananas, 3);
Console.WriteLine(formattedText);

var pears = 6;
var mixedText = string.Format("I have {0} apples, {2} bananas and {1} pears. Did I mention I have {2} bananas?", apples, pears, 3);
Console.WriteLine(mixedText);

// String interpolation
var myApples = 2;
var myPears = 5;
var myBananas = 10;
string myString = $"I have {myApples} apples, {myPears} pears and {(myApples > 2 ? myBananas : myBananas + 5)} bananas";
Console.WriteLine(myString);

var word = "too";
var escapedText = $"{{I am just a regular string}}! This other string is {word}.";
Console.WriteLine(escapedText);

// Raw string literal with variables
var fruit = "apples";
var count = 3;
var shoppingNote = $"""
    Shopping list:
      - {count} "{fruit}"
      - {count * 2} pears
    """;
Console.WriteLine(shoppingNote);

// Template known only at run time
var template = LoadGreetingTemplate();
var greeting = string.Format(template, "Ana", 4);
Console.WriteLine(greeting);

static string LoadGreetingTemplate() => "Hello {0}, you have {1} new messages";
