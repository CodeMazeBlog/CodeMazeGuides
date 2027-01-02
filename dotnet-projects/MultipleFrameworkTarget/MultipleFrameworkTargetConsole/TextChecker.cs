public static class TextChecker
{
    public static bool HasWhiteSpace(string text)
    {
#if NET11_0_OR_GREATER
        return text.AsSpan().ContainsAnyWhiteSpace();
#else
        return text.Any(char.IsWhiteSpace);
#endif
    }
}
