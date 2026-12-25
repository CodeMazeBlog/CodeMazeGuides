using System.Numerics;

namespace Tests;

public class MathUnitTest
{
    private const double Tolerance = 1e-12;

    [Fact]
    public void WhenCallingBasicMethods_ThenResultsMatchTheArticle()
    {
        Assert.Equal(1, Math.Abs(-1));
        Assert.Equal(3.7, Math.Max(3.7, 1.8));
        Assert.Equal(9, Math.Max(5, Math.Max(9, 7)));
        Assert.Equal(10, Math.Max(5, 10));
        Assert.IsType<double>(Math.Max(3, 2.5));
        Assert.Equal(5, Math.Min(5, 10));
        Assert.Equal(-10, Math.MaxMagnitude(-10.0, 3.0));
        Assert.Equal(3, Math.MinMagnitude(-10.0, 3.0));
        Assert.True(Math.BitDecrement(1.123) < 1.123);
        Assert.True(Math.BitIncrement(1.123) > 1.123);
        Assert.Equal(2, Math.Cbrt(8.0), Tolerance);
        Assert.Equal(-2, Math.Cbrt(-8.0), Tolerance);
        Assert.Equal(-10, Math.CopySign(10.0, -2.0));
        Assert.Equal((2, 1), Math.DivRem(15, 7));
        Assert.Equal(5, Math.FusedMultiplyAdd(1.0, 2.0, 3.0));
        Assert.Equal(-1, Math.IEEERemainder(3, 2));
        Assert.Equal(1, 3 % 2);
        Assert.Equal(0.5, Math.ReciprocalEstimate(2.0), 0.01);
        Assert.Equal(0.5, Math.ReciprocalSqrtEstimate(4.0), 0.01);
        Assert.Equal(-1, Math.Sign(-5.0));
        Assert.Equal(2, Math.Sqrt(4.0));
        Assert.Equal(3, Math.Sqrt(9));
    }

    [Fact]
    public void WhenMultiplyingBigNumbers_ThenBigMulKeepsTheFullProduct()
    {
        Assert.Equal(4611686014132420609, Math.BigMul(int.MaxValue, int.MaxValue));

        long higherBits = Math.BigMul(long.MaxValue, long.MaxValue, out long lowerBits);
        Assert.Equal(4611686018427387903, higherBits);
        Assert.Equal(1, lowerBits);

        Int128 product = Math.BigMul(long.MaxValue, long.MaxValue);
        Assert.Equal(Int128.Parse("85070591730234615847396907784232501249"), product);
    }

    [Fact]
    public void WhenCallingExponentialMethods_ThenResultsMatchTheArticle()
    {
        Assert.Equal(2.718281828459045, Math.Exp(1), Tolerance);
        Assert.Equal(3, Math.ILogB(9.0));
        Assert.Equal(-2, Math.ILogB(0.3));
        Assert.Equal(-1, (int)Math.Log2(0.3));
        Assert.Equal(4, Math.Log(Math.Exp(4.0)), Tolerance);
        Assert.Equal(2, Math.Log(100, 10), Tolerance);
        Assert.Equal(3, Math.Log(1000, 10), Tolerance);
        Assert.Equal(3, Math.Log10(1000), Tolerance);
        Assert.Equal(4, Math.Log2(16), Tolerance);
        Assert.Equal(27, Math.Pow(3.0, 3.0));
        Assert.Equal(1024, Math.Pow(2, 10));
        Assert.Equal(12, Math.ScaleB(3.0, 2));
    }

    [Fact]
    public void WhenPowerIsTooBigForDouble_ThenOnlyBigIntegerIsExact()
    {
        var exact = BigInteger.Pow(3, 35);

        Assert.Equal(BigInteger.Parse("50031545098999707"), exact);
        Assert.NotEqual(exact, new BigInteger(Math.Pow(3, 35)));
        Assert.Equal(50031545098999704, (long)Math.Pow(3, 35));
    }

    [Fact]
    public void WhenCallingTrigonometricMethods_ThenResultsMatchTheArticle()
    {
        Assert.Equal(0, Math.Sin(Math.PI), Tolerance);
        Assert.NotEqual(0, Math.Sin(Math.PI));
        Assert.Equal(-1, Math.Cos(Math.PI), Tolerance);
        Assert.Equal(0, Math.Tan(Math.PI), Tolerance);
        Assert.NotEqual(0, Math.Tan(Math.PI));
        Assert.Equal(0.5, Math.Sin(double.DegreesToRadians(30)), Tolerance);
        Assert.NotEqual(1, Math.Sin(90), 0.1);
        Assert.Equal((0, 1), Math.SinCos(0.0));
        Assert.Equal(Math.PI * 0.5, Math.Asin(1), Tolerance);
        Assert.Equal(Math.PI * 0.5, Math.Acos(0), Tolerance);
        Assert.Equal(Math.PI, Math.Acos(-1), Tolerance);
        Assert.Equal(Math.PI * 0.5, Math.Atan(double.PositiveInfinity), Tolerance);
        Assert.Equal(2.356194490192345, Math.Atan2(1, -1), Tolerance);
        Assert.Equal(135, double.RadiansToDegrees(Math.Atan2(1, -1)), Tolerance);
        Assert.Equal(-45, double.RadiansToDegrees(Math.Atan(1.0 / -1)), Tolerance);
        Assert.Equal(0, Math.Sinh(0));
        Assert.Equal(1, Math.Cosh(0.0));
        Assert.Equal(0, Math.Tanh(0.0));
        Assert.Equal(0, Math.Asinh(0.0));
        Assert.Equal(0, Math.Acosh(1.0));
        Assert.Equal(0, Math.Atanh(0.0));
    }

    [Fact]
    public void WhenRounding_ThenResultsMatchTheArticle()
    {
        Assert.Equal(4, Math.Ceiling(3.001));
        Assert.Equal(1, Math.Ceiling(1.0));
        Assert.Equal(0, Math.Clamp(0.0, -1.0, 2.0));
        Assert.Equal(-1, Math.Clamp(-10.0, -1.0, 2.0));
        Assert.Equal(2, Math.Clamp(10.0, -1.0, 2.0));
        Assert.Equal(10, Math.Clamp(15, 0, 10));
        Assert.Equal(1, Math.Floor(1.0));
        Assert.Equal(1, Math.Floor(1.3));
        Assert.Equal(1, Math.Floor(1.999));
        Assert.Equal(-3, Math.Floor(-2.2));
        Assert.Equal(1, Math.Round(1.49));
        Assert.Equal(1.5, Math.Round(1.49, 1));
        Assert.Equal(2, Math.Round(2.5));
        Assert.Equal(4, Math.Round(3.5));
        Assert.Equal(3, Math.Round(2.5, MidpointRounding.AwayFromZero));
        Assert.Equal(-2, Math.Truncate(-2.2));
        Assert.Equal(2, Math.Truncate(2.2));
    }

    [Fact]
    public void WhenReadingConstants_ThenValuesMatchTheArticle()
    {
        Assert.Equal(3.141592653589793, Math.PI);
        Assert.Equal(2.718281828459045, Math.E);
        Assert.Equal(6.283185307179586, Math.Tau);
        Assert.Equal(2 * Math.PI, Math.Tau);
    }

    [Fact]
    public void WhenUsingMathFAndNumericTypes_ThenResultsMatchTheArticle()
    {
        Assert.IsType<double>(Math.Sqrt(2f));
        Assert.IsType<float>(MathF.Sqrt(2f));
        Assert.IsType<float>(Math.Clamp(2f, 0f, 1f));
        Assert.Equal(1.4142135f, MathF.Sqrt(2f));
        Assert.Equal(Math.Sqrt(2), double.Sqrt(2));
        Assert.Equal(8, int.Max(3, 8));
        Assert.Equal(5, double.Hypot(3, 4));
        Assert.Equal(12.5, double.Lerp(10, 20, 0.25));
        Assert.IsType<decimal>(Math.Round(2.5m));
        Assert.IsType<decimal>(Math.Abs(-2.5m));
        Assert.IsType<decimal>(Math.Max(1m, 2m));
    }

    [Fact]
    public void WhenInputIsInvalid_ThenResultIsNaNOrException()
    {
        var smallest = int.MinValue;
        var zero = 0;
        var min = 10;

        Assert.True(double.IsNaN(Math.Sqrt(-1)));
        Assert.True(double.IsNaN(Math.Log(-1)));
        Assert.True(double.IsNaN(Math.Asin(2)));
        Assert.True(double.IsNaN(Math.Acos(2)));
        Assert.True(double.IsNaN(Math.Max(1.0, double.NaN)));
        Assert.True(double.IsNaN(Math.Min(double.NaN, 1.0)));
        Assert.Equal(double.NegativeInfinity, Math.Log(0));
        Assert.Throws<OverflowException>(() => Math.Abs(smallest));
        Assert.Throws<DivideByZeroException>(() => Math.DivRem(15, zero));
        Assert.Throws<ArgumentException>(() => Math.Clamp(5, min, 1));
    }
}
