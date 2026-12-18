namespace ListExistsInAnotherCSharp;

public static class CompareListsExamples
{
    public static bool CompareListUsingIteration(List<int> firstList, List<int> secondList)
    {
        foreach (var item in firstList)
        {
            if (secondList.Contains(item))
            {
                return true;
            }
        }

        return false;
    }

    public static bool CompareListUsingIntersect(List<int> firstList, List<int> secondList)
    {
        return firstList.Intersect(secondList).Any();
    }

    public static bool CompareListUsingAnyContains(List<int> firstList, List<int> secondList)
    {
        return secondList.Any(firstList.Contains);
    }

    public static bool CompareListUsingExcept(List<int> firstList, List<int> secondList)
    {
        return secondList.Except(firstList).Count() != secondList.Distinct().Count();
    }

    public static bool CompareListUsingWhereAny(List<int> firstList, List<int> secondList)
    {
        return secondList.Where(firstList.Contains).Any();
    }

    public static bool ContainsAllUsingAll(List<int> firstList, List<int> secondList)
    {
        return firstList.All(secondList.Contains);
    }

    public static bool ContainsAllUsingExcept(List<int> firstList, List<int> secondList)
    {
        return !firstList.Except(secondList).Any();
    }

    public static bool ContainsAllUsingHashSet(List<int> firstList, List<int> secondList)
    {
        return secondList.ToHashSet().IsSupersetOf(firstList);
    }
}
