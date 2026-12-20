namespace ConvertStringToSpan
{
    public static class SpanExtensions
    {
        public static int CountCommas(this ReadOnlySpan<char> text)
        {
            return text.Count(',');
        }
    }
}
