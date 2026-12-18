namespace FindTheMaximumValue;

public class Score(string player, int points) : IComparable<Score>
{
    public string Player { get; } = player;
    public int Points { get; } = points;

    public int CompareTo(Score? other) => other is null ? 1 : Points.CompareTo(other.Points);
}
