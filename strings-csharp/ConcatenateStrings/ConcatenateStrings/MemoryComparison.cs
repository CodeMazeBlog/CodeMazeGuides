using System.Text;

namespace ConcatenateStrings;

public static class MemoryComparison
{
    private const string Piece = "0123456789";

    public static string AppendWithPlusEquals(int count)
    {
        string result = String.Empty;

        for (var index = 0; index < count; index++)
        {
            result += Piece;
        }

        return result;
    }

    public static string AppendWithStringBuilder(int count)
    {
        StringBuilder stringBuilder = new StringBuilder();

        for (var index = 0; index < count; index++)
        {
            stringBuilder.Append(Piece);
        }

        return stringBuilder.ToString();
    }

    public static long MeasureAllocatedBytes(Func<string> concatenate)
    {
        concatenate();

        long before = GC.GetAllocatedBytesForCurrentThread();
        concatenate();

        return GC.GetAllocatedBytesForCurrentThread() - before;
    }
}
