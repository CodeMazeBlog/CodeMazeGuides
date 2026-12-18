using System.Globalization;
using ConvertString2Int;

var stringValue = "3";
var number = 0;

number = int.Parse(stringValue);
Console.WriteLine($"Converted '{stringValue}' to {number} using 'int.Parse()'");

if (int.TryParse(stringValue, out number))
{
    Console.WriteLine($"Converted '{stringValue}' to {number} using 'int.TryParse()'");
}

number = Convert.ToInt32(stringValue);
Console.WriteLine($"Converted '{stringValue}' to {number} using 'Convert.ToInt32()'");

number = CustomConvert.Parse(stringValue);
Console.WriteLine($"Converted '{stringValue}' to {number} using 'CustomConvert.Parse()'");

var digit = '3';
Console.WriteLine($"(int)'{digit}' is {(int)digit}, but '{digit}' - '0' is {digit - '0'}");

var styles = NumberStyles.Integer | NumberStyles.AllowThousands;
var fromUs = int.Parse("1,250", styles, CultureInfo.InvariantCulture);
var fromGermany = int.Parse("1.250", styles, new CultureInfo("de-DE"));
Console.WriteLine($"Invariant '1,250' is {fromUs}, German '1.250' is {fromGermany}");
