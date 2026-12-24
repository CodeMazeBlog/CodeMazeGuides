using System.Drawing;
using GenerateRandomColorName;

namespace Tests;

public class KnownColorTests
{
    [Fact]
    public void GivenGenerator_WhenGetRandomKnownColorCalled_ThenColorIsFromKnownColorEnum()
    {
        Color color = KnownColorGenerator.GetRandomKnownColor();

        Assert.True(color.IsKnownColor, "The color should be a known color.");
    }

    [Fact]
    public void GivenGenerator_WhenGetRandomKnownColorCalled_ThenReturnsNonDefaultColorObject()
    {
        Color color = KnownColorGenerator.GetRandomKnownColor();

        Assert.False(color.IsEmpty, "The returned color should not be the default (empty) Color object.");
    }

    [Fact]
    public void GivenGenerator_WhenGetRandomWebColorCalled_ThenReturnsVisibleNonSystemColor()
    {
        Color color = KnownColorGenerator.GetRandomWebColor();

        Assert.True(color.IsKnownColor);
        Assert.False(color.IsSystemColor);
        Assert.Equal(255, color.A);
    }

    [Fact]
    public void GivenGenerator_WhenAllWebColorsRequested_ThenNoneIsSystemTransparentOrRepeated()
    {
        Color[] colors = KnownColorGenerator.GetRandomWebColors(int.MaxValue);

        Assert.NotEmpty(colors);
        Assert.DoesNotContain(colors, color => color.IsSystemColor || color.A == 0);
        Assert.Equal(colors.Length, colors.Select(color => color.ToArgb()).Distinct().Count());
    }

    [Fact]
    public void GivenGenerator_WhenGetRandomWebColorsCalled_ThenReturnsRequestedNumberOfColors()
    {
        Color[] colors = KnownColorGenerator.GetRandomWebColors(3);

        Assert.Equal(3, colors.Length);
    }

    [Fact]
    public void GivenGenerator_WhenGetRandomRgbColorCalled_ThenReturnsOpaqueColorWithoutName()
    {
        Color color = KnownColorGenerator.GetRandomRgbColor();

        Assert.Equal(255, color.A);
        Assert.False(color.IsKnownColor);
    }

    [Fact]
    public void GivenColor_WhenToHexCalled_ThenReturnsRedGreenBlueInHex()
    {
        string hex = KnownColorGenerator.ToHex(Color.MistyRose);

        Assert.Equal("#FFE4E1", hex);
    }
}
