namespace DirectoryMethods;

class Program
{
    public static void CreateDirectory()
    {
        string path = Path.Combine("DirectoryExample", "SubDir1", "SubDir2");

        DirectoryInfo di = Directory.CreateDirectory(path);

        Console.WriteLine($"Full name: {di.FullName}, Name: {di.Name}, Parent: {di.Parent}");
    }

    public static void DeleteEmptyDirectory()
    {
        string path = Path.Combine("DirectoryExample", "SubDir1", "SubDir2");

        Directory.Delete(path);

        Console.WriteLine($"The directory exists: {Directory.Exists(path)}");
    }

    public static void MoveDirectory()
    {
        string path = "DirectoryExample";
        string moveTo = "MoveDirectory";

        Directory.Move(path, moveTo);

        Console.WriteLine($"The old directory exists: {Directory.Exists(path)}");
        Console.WriteLine($"The subdirectory moved too: {Directory.Exists(Path.Combine(moveTo, "SubDir1"))}");
    }

    public static void DeleteDirectoryWithItsContent()
    {
        string path = "MoveDirectory";

        Directory.Delete(path, true);

        Console.WriteLine($"The directory exists: {Directory.Exists(path)}");
    }

    static void Main(string[] args)
    {
        CreateDirectory();
        DeleteEmptyDirectory();
        MoveDirectory();
        DeleteDirectoryWithItsContent();
    }
}
