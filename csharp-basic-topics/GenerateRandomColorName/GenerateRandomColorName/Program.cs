using System.Drawing;
using GenerateRandomColorName;

Color randomColor = KnownColorGenerator.GetRandomKnownColor();

Console.WriteLine("Random Known Color: " + randomColor.Name);

Color webColor = KnownColorGenerator.GetRandomWebColor();

Console.WriteLine("Random Web Color: " + webColor.Name);

string[] stocks = ["Contoso", "Fabrikam", "Northwind"];
Color[] lineColors = KnownColorGenerator.GetRandomWebColors(stocks.Length);

for (int i = 0; i < stocks.Length; i++)
{
    Console.WriteLine($"{stocks[i]}: {lineColors[i].Name}");
}

Color rgbColor = KnownColorGenerator.GetRandomRgbColor();

Console.WriteLine("Random RGB Color: " + KnownColorGenerator.ToHex(rgbColor));
Console.WriteLine("Name: " + rgbColor.Name);
