using System.Collections;

namespace HashtableInCSharp;

public static class HashtableDemo
{
    public static void PrintHashTableContent(Hashtable userHashTable)
    {
        foreach (DictionaryEntry entry in userHashTable)
        {
            Console.WriteLine($"UserId:{entry.Key} UserName:{entry.Value}");
        }
    }

    public static Hashtable CreateEmptyHashTable() => new();

    public static Hashtable CreateHashTableWithInitialCapacity(int initialCapacity)
        => new(initialCapacity);

    public static Hashtable CreateHashTableFromDictionary(Dictionary<int, User> dictionary)
        => new(dictionary);

    public static Hashtable AddSampleDataToHashTable(Hashtable userHashTable, List<User> userList)
    {
        foreach (var user in userList)
        {
            userHashTable.Add(user.Id, user);
        }

        return userHashTable;
    }

    public static User? RetrieveElementFromHashTable(Hashtable userHashTable, int id)
    {
        return (User?)userHashTable[id];
    }

    public static IList<User> RetrieveAllElementsFromHashTable(Hashtable userHashTable)
    {
        var userList = new List<User>(userHashTable.Count);

        foreach (DictionaryEntry entry in userHashTable)
        {
            if (entry.Value is User user)
            {
                userList.Add(user);
            }
        }

        return userList;
    }

    public static Hashtable UpdateElementInHashTable(Hashtable userHashTable, int id)
    {
        if (userHashTable.ContainsKey(id))
        {
            userHashTable[id] = new User() { Id = id, FirstName = "Henry", LastName = "Stafford" };
        }

        return userHashTable;
    }

    public static Hashtable RemoveElementFromHashTable(Hashtable userHashTable, int id)
    {
        userHashTable.Remove(id);

        return userHashTable;
    }

    public static Hashtable RemoveAllElementsFromHashTable(Hashtable userHashTable)
    {
        userHashTable.Clear();

        return userHashTable;
    }

    public static Hashtable CloneHashTable(Hashtable hashTable)
    {
        return (Hashtable)hashTable.Clone();
    }

    public static Hashtable SynchronizeHashtable(Hashtable hashTable)
    {
        return Hashtable.Synchronized(hashTable);
    }

    public static void PrintSynchronizedHashTableContent(Hashtable synchronizedHashTable)
    {
        lock (synchronizedHashTable.SyncRoot)
        {
            PrintHashTableContent(synchronizedHashTable);
        }
    }
}
