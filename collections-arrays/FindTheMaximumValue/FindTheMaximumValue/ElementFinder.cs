namespace FindTheMaximumValue;

public class ElementFinder
{
    public int GetLargestElementUsingMax(int[] sourceArray)
    {
        return sourceArray.Max();
    }

    public int GetLargestElementUsingOrderByDescending(int[] sourceArray)
    {
        return sourceArray.OrderByDescending(x => x).First();
    }

    public int GetLargestElementUsingMaxBy(int[] sourceArray)
    {
        return sourceArray.MaxBy(x => x);
    }

    public int GetSmallestElementUsingMinBy(int[] sourceArray)
    {
        return sourceArray.MinBy(x => x);
    }

    public int GetLargestElementUsingFor(int[] sourceArray)
    {
        int maxElement = sourceArray[0];
        for (int index = 1; index < sourceArray.Length; index++)
        {
            if (sourceArray[index] > maxElement)
                maxElement = sourceArray[index];
        }

        return maxElement;
    }

    public int? GetLargestElementOrNull(int[] sourceArray)
    {
        return sourceArray.Length > 0 ? sourceArray.Max() : null;
    }

    public Score GetLargestElementUsingMax(Score[] scores)
    {
        return scores.Max()!;
    }

    public Score GetLargestElementUsingOrderByDescending(Score[] scores)
    {
        return scores.OrderByDescending(x => x.Points).First();
    }

    public Score GetLargestElementUsingMaxBy(Score[] scores)
    {
        return scores.MaxBy(x => x.Points)!;
    }

    public Score GetLargestElementUsingFor(Score[] scores)
    {
        var maxElement = scores[0];
        for (int index = 1; index < scores.Length; index++)
        {
            if (scores[index].Points > maxElement.Points)
                maxElement = scores[index];
        }

        return maxElement;
    }
}
