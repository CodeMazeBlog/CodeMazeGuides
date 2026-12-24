using ConvertIAsyncEnumerableToListLibrary.Model;

namespace ConvertIAsyncEnumerableToListLibrary;
public static class AsyncUserListConverter
{
    public static async Task<List<User>> GetUsersAsListAsync(int delayMilliseconds = 500)
    {
        var usersAsync = UserPageFetcher.GetUsersAsync(delayMilliseconds);

        return await usersAsync.ToListAsync();
    }

    public static async Task<List<User>> GetUsersWithAwaitForeachAsync(int delayMilliseconds = 500)
    {
        var users = new List<User>();

        await foreach (var user in UserPageFetcher.GetUsersAsync(delayMilliseconds))
        {
            users.Add(user);
        }

        return users;
    }

    public static async Task<List<User>> GetUsersAsListAsyncWithCancellationToken
    (int delayMilliseconds = 500, CancellationToken cancellationToken = default)
    {
        var usersAsync = UserPageFetcher
            .GetUsersAsyncWithCancellationToken(delayMilliseconds, cancellationToken);

        return await usersAsync.ToListAsync(cancellationToken);
    }
}
