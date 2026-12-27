namespace GenericConstraints;

public class CollectionInitializer<T> where T: Student
{
    private T[] collection;

    public CollectionInitializer(int collectionLength)
    {
        collection = new T[collectionLength];
    }

    public void AddElementsToCollection(params T[] elements)
    {
        for (int i = 0; i < elements.Length; i++)
        {
            collection[i] = elements[i];
        }
    }

    public T[] RetrieveAllElements()
    {
        return collection;
    }

    public T RetrieveElementOnIndex(int index)
    {
        return collection[index];
    }

    public void PrintNames()
    {
        foreach (T element in collection)
        {
            Console.WriteLine(element.Name);
        }
    }
}
