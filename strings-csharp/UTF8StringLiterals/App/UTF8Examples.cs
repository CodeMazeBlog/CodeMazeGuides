using System.Text;

namespace App;

public static class UTF8Examples
{
    private static ReadOnlySpan<byte> GetMethod => "GET "u8;

    public static bool IsGetRequest(ReadOnlySpan<byte> request)
    {
        return request.StartsWith(GetMethod);
    }

    public static int EncodeToBuffer(string text, Span<byte> buffer)
    {
        return Encoding.UTF8.GetBytes(text, buffer);
    }
}
