namespace AsynchronousProgrammingPatterns.Providers;

public static class ApmExtensions
{
    public static Task<int> ReadTaskAsync(this FileStream stream, byte[] buffer)
    {
        return Task<int>.Factory.FromAsync(
            stream.BeginRead, stream.EndRead, buffer, 0, buffer.Length, null);
    }
}
