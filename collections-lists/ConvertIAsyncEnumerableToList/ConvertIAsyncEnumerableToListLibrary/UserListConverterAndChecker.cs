namespace ConvertIAsyncEnumerableToListLibrary;
public static class UserListConverterAndChecker
{
    public static async Task ConvertAndCheckUserListTypeAsync()
    {
        var usersList = await AsyncUserListConverter.GetUsersAsListAsync();

        Console.WriteLine(usersList.GetType());
    }

    public static async Task ConvertWithTimeoutAsync()
    {
        using var cancellationTokenSource = new CancellationTokenSource(TimeSpan.FromMilliseconds(700));

        try
        {
            var users = await AsyncUserListConverter
                .GetUsersAsListAsyncWithCancellationToken(500, cancellationTokenSource.Token);

            Console.WriteLine($"We got {users.Count} users");
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("Canceled, so we have no list");
        }
    }
}
