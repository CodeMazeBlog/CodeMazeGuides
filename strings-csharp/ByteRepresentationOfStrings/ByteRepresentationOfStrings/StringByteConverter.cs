using System.Buffers.Binary;
using System.Runtime.InteropServices;

namespace ByteRepresentationOfStrings;

public static class StringByteConverter
{
    public static byte[] GetBytes(string str)
    {
        var bytes = new byte[str.Length * sizeof(char)];
        Buffer.BlockCopy(str.ToCharArray(), 0, bytes, 0, bytes.Length);

        return bytes;
    }

    public static string GetString(byte[] bytes)
    {
        var chars = new char[bytes.Length / sizeof(char)];
        Buffer.BlockCopy(bytes, 0, chars, 0, bytes.Length);

        return new string(chars);
    }

    public static byte[] GetBytesWithSpan(ReadOnlySpan<char> charSpan)
    {
        ReadOnlySpan<byte> byteSpan = MemoryMarshal.AsBytes(charSpan);

        return byteSpan.ToArray();
    }

    public static string GetStringWithSpan(byte[] bytes)
    {
        Span<char> charsSpan = MemoryMarshal.Cast<byte, char>(bytes);

        return new string(charsSpan);
    }

    public static byte[] GetLittleEndianBytes(string str)
    {
        var bytes = new byte[str.Length * sizeof(char)];
        for (var i = 0; i < str.Length; i++)
        {
            BinaryPrimitives.WriteUInt16LittleEndian(bytes.AsSpan(i * sizeof(char)), str[i]);
        }

        return bytes;
    }

    public static string GetStringFromLittleEndianBytes(byte[] bytes)
    {
        var chars = new char[bytes.Length / sizeof(char)];
        for (var i = 0; i < chars.Length; i++)
        {
            chars[i] = (char)BinaryPrimitives.ReadUInt16LittleEndian(bytes.AsSpan(i * sizeof(char)));
        }

        return new string(chars);
    }
}
