namespace Tests;

public class DataTypesAndVariablesTests
{
    [Fact]
    public void ProgramPrintsTheValuesOfItsVariables()
    {
        var lines = ConsoleRunner.Run("DataTypesAndVariables");

        Assert.Equal(["4", "0", "4294967295", "10", "This is a text", "30", "25", "150", "A", "John"], lines);
    }

    [Fact]
    public void WholeNumberTypesHaveTheSizesInTheTable()
    {
        Assert.Equal(1, sizeof(sbyte));
        Assert.Equal(1, sizeof(byte));
        Assert.Equal(2, sizeof(short));
        Assert.Equal(2, sizeof(ushort));
        Assert.Equal(4, sizeof(int));
        Assert.Equal(4, sizeof(uint));
        Assert.Equal(8, sizeof(long));
        Assert.Equal(8, sizeof(ulong));
    }

    [Fact]
    public void OtherBasicTypesHaveTheSizesInTheTables()
    {
        Assert.Equal(4, sizeof(float));
        Assert.Equal(8, sizeof(double));
        Assert.Equal(16, sizeof(decimal));
        Assert.Equal(2, sizeof(char));
        Assert.Equal(1, sizeof(bool));
    }

    [Fact]
    public void WholeNumberTypesHaveTheRangesInTheTable()
    {
        Assert.Equal((-128, 127), (sbyte.MinValue, sbyte.MaxValue));
        Assert.Equal((0, 255), (byte.MinValue, byte.MaxValue));
        Assert.Equal((-32_768, 32_767), (short.MinValue, short.MaxValue));
        Assert.Equal((0, 65_535), (ushort.MinValue, ushort.MaxValue));
        Assert.Equal((-2_147_483_648, 2_147_483_647), (int.MinValue, int.MaxValue));
        Assert.Equal((0u, 4_294_967_295u), (uint.MinValue, uint.MaxValue));
        Assert.Equal((-9_223_372_036_854_775_808, 9_223_372_036_854_775_807), (long.MinValue, long.MaxValue));
        Assert.Equal((0ul, 18_446_744_073_709_551_615ul), (ulong.MinValue, ulong.MaxValue));
        Assert.Equal((0, 65_535), ((int)char.MinValue, (int)char.MaxValue));
    }

    [Fact]
    public void FloatingPointTypesHaveTheLimitsInTheTable()
    {
        Assert.Equal(3.4028235E+38f, float.MaxValue);
        Assert.Equal(-3.4028235E+38f, float.MinValue);
        Assert.Equal(1.7976931348623157E+308, double.MaxValue);
        Assert.Equal(-1.7976931348623157E+308, double.MinValue);
        Assert.Equal(79_228_162_514_264_337_593_543_950_335m, decimal.MaxValue);
        Assert.Equal(-79_228_162_514_264_337_593_543_950_335m, decimal.MinValue);
    }

    [Fact]
    public void AnEmojiNeedsTwoCharValues() => Assert.Equal(2, "\U0001F600".Length);

    [Fact]
    public void CopyOfAValueTypeVariableIsIndependent()
    {
        int valueVariable = 150;
        int copy = valueVariable;
        copy = 200;

        Assert.Equal(150, valueVariable);
        Assert.Equal(200, copy);
    }

    [Fact]
    public void CopyOfAReferenceTypeVariablePointsToTheSameObject()
    {
        int[] original = [150];
        int[] copy = original;
        copy[0] = 200;

        Assert.Equal(200, original[0]);
    }
}
