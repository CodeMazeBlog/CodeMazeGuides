namespace GenericListOfAnonymousTypes;

public static class GenericMethod
{
    public static List<T> CreateGenericList<T>(T[] listItems)
    {
        return new List<T>(listItems);
    }
}
