using System.Runtime.InteropServices;
using System.Security.Cryptography;

public static class MemoryConversions
{
    public static byte[] GetArrayOrCopy(ReadOnlyMemory<byte> memory)
    {
        if (MemoryMarshal.TryGetArray(memory, out ArraySegment<byte> segment)
            && segment.Offset == 0
            && segment.Count == segment.Array!.Length)
        {
            return segment.Array;
        }

        return memory.ToArray();
    }

    public static byte[] ReadOnlyMemoryToByteArray<T>(ReadOnlyMemory<T> input) where T : struct
    {
        return MemoryMarshal.AsBytes(input.Span).ToArray();
    }

    public static byte[] SaveText(string path, ReadOnlyMemory<char> text)
    {
        using var stream = new FileStream(path, FileMode.Create, FileAccess.Write);
        byte[] byteArray = MemoryMarshal.AsBytes(text.Span).ToArray();
        stream.Write(byteArray, 0, byteArray.Length);

        return SHA256.HashData(byteArray);
    }

    public static byte[] SaveTextWithoutCopy(string path, ReadOnlyMemory<char> text)
    {
        using var stream = new FileStream(path, FileMode.Create, FileAccess.Write);
        ReadOnlySpan<byte> bytes = MemoryMarshal.AsBytes(text.Span);
        stream.Write(bytes);

        return SHA256.HashData(bytes);
    }
}
