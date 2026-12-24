using System.Drawing;

namespace GenerateRandomColorName;

public static class KnownColorGenerator
{
    private static readonly KnownColor[] _allColors = Enum.GetValues<KnownColor>();

    private static readonly Color[] _webColors = Enum.GetValues<KnownColor>()
        .Select(Color.FromKnownColor)
        .Where(color => !color.IsSystemColor && color != Color.Transparent)
        .ToArray();

    public static Color GetRandomKnownColor()
    {
        int index = Random.Shared.Next(_allColors.Length);
        KnownColor randomColorName = _allColors[index];

        return Color.FromKnownColor(randomColorName);
    }

    public static Color GetRandomWebColor()
    {
        return _webColors[Random.Shared.Next(_webColors.Length)];
    }

    public static Color[] GetRandomWebColors(int count)
    {
        return _webColors
            .DistinctBy(color => color.ToArgb())
            .Shuffle()
            .Take(count)
            .ToArray();
    }

    public static Color GetRandomRgbColor()
    {
        int red = Random.Shared.Next(256);
        int green = Random.Shared.Next(256);
        int blue = Random.Shared.Next(256);

        return Color.FromArgb(red, green, blue);
    }

    public static string ToHex(Color color)
    {
        return $"#{color.R:X2}{color.G:X2}{color.B:X2}";
    }
}
