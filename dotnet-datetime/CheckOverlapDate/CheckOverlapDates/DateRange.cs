public record DateRange
{
    public DateOnly Start { get; }
    public DateOnly End { get; }

    public DateRange(DateOnly start, DateOnly end)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(end, start);

        Start = start;
        End = end;
    }

    public bool Overlap(DateRange range)
    {
        return Start < range.End && End > range.Start;
    }

    public DateRange? Intersect(DateRange range)
    {
        if (!Overlap(range))
        {
            return null;
        }

        var start = Start > range.Start ? Start : range.Start;
        var end = End < range.End ? End : range.End;

        return new DateRange(start, end);
    }
}