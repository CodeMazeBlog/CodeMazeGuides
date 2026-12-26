using System.Runtime.CompilerServices;

namespace CheckIfNumberIsPowerOf2;

public static class PowerOf2Verifier
{
    public static bool CheckWithLog(long n)
    {
        var log = Math.Log2(n);

        return log == Math.Floor(log) && n > 0;
    }

    public static bool CheckWithBitMaskV1(int n) => (n & (-n)) == n && n > 0;

    // The unary minus is not defined for ulong (CS0023), so we write the two's complement by hand
    public static bool CheckWithBitMaskV2(ulong n) => (n & (~n + 1)) == n && n > 0;

    public static bool CheckWithBitMaskV3(int n) => (n & (n - 1)) == 0 && n > 0;

    // Copy of BitOperations.IsPow2(int), for projects that target a version older than .NET 6
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool IsPow2(int value) => (value & (value - 1)) == 0 && value > 0;
}
