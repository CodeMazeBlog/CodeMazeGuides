namespace HowToCalculateADirectorySize;

public class DirectorySizeCalculator
{
    public static long GetSizeWithEnumeration(DirectoryInfo directory)
    {
        var options = new EnumerationOptions
        {
            RecurseSubdirectories = true,
            AttributesToSkip = 0
        };

        return directory.EnumerateFiles("*", options).Sum(file => file.Length);
    }

    public static long GetSizeWithRecursion(DirectoryInfo directory)
    {
        if (directory == null || !directory.Exists)
        {
            throw new DirectoryNotFoundException("Directory does not exist.");
        }

        long size = 0;

        try
        {
            size += directory.GetFiles().Sum(file => file.Length);

            size += directory.GetDirectories().Sum(GetSizeWithRecursion);
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine($"We do not have access to {directory}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"We encountered an error processing {directory}: ");
            Console.WriteLine($"{ex.Message}");
        }

        return size;
    }

    public static long GetSizeByIteration(string directoryPath)
    {
        if (!Directory.Exists(directoryPath))
        {
            throw new DirectoryNotFoundException("Directory does not exist.");
        }

        long size = 0;
        var stack = new Stack<DirectoryInfo>();

        stack.Push(new DirectoryInfo(directoryPath));

        while (stack.Count > 0)
        {
            var directory = stack.Pop();

            try
            {
                foreach (var file in directory.EnumerateFiles())
                {
                    size += file.Length;
                }

                foreach (var subDirectory in directory.EnumerateDirectories())
                {
                    if (subDirectory.LinkTarget is null)
                    {
                        stack.Push(subDirectory);
                    }
                }
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine($"We do not have access to {directory}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"We encountered an error processing {directory}: ");
                Console.WriteLine($"{ex.Message}");
            }
        }

        return size;
    }

    public static long GetSizeByParallelProcessing(DirectoryInfo directory,
        SearchOption searchOption = SearchOption.AllDirectories)
    {
        if (directory == null || !directory.Exists)
        {
            throw new DirectoryNotFoundException("Directory does not exist.");
        }

        var options = new EnumerationOptions
        {
            RecurseSubdirectories = searchOption == SearchOption.AllDirectories,
            AttributesToSkip = 0
        };

        long size = 0;

        try
        {
            Parallel.ForEach(directory.EnumerateFiles("*", options), fileInfo =>
            {
                try
                {
                    Interlocked.Add(ref size, fileInfo.Length);
                }
                catch (UnauthorizedAccessException)
                {
                    Console.WriteLine($"Unauthorized access to {fileInfo.FullName}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error processing {fileInfo.FullName}: ");
                    Console.WriteLine($"{ex.Message}");
                }
            });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error processing {directory.FullName}: ");
            Console.WriteLine($"{ex.Message}");
        }

        return size;
    }
}
