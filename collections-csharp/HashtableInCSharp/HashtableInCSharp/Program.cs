using HashtableInCSharp;

var userHashTable = HashtableDemo.CreateHashTableFromDictionary(SharedData.UserDictionary);

// Hashtable content before adding data to it
HashtableDemo.PrintHashTableContent(userHashTable);
Console.WriteLine();

// Hashtable content after adding data to it
HashtableDemo.AddSampleDataToHashTable(userHashTable, SharedData.UserList);
HashtableDemo.PrintHashTableContent(userHashTable);
Console.WriteLine();

// Hashtable content after updating the user with id 2
HashtableDemo.UpdateElementInHashTable(userHashTable, 2);
HashtableDemo.PrintHashTableContent(userHashTable);
Console.WriteLine();

// Hashtable content after removing the user with id 5
HashtableDemo.RemoveElementFromHashTable(userHashTable, 5);
HashtableDemo.PrintHashTableContent(userHashTable);
Console.WriteLine();

// A HashSet<T> holds only the ids, the Hashtable maps an id to a user
HashSet<int> blockedUserIds = [2, 7];

Console.WriteLine($"Is user 2 blocked? {blockedUserIds.Contains(2)}");
Console.WriteLine($"Who is user 2? {userHashTable[2]}");
Console.WriteLine($"Did we block user 2 again? {blockedUserIds.Add(2)}");
