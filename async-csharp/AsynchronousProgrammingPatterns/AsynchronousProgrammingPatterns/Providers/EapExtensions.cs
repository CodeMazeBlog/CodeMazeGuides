using AsynchronousProgrammingPatterns.Services.Models;

namespace AsynchronousProgrammingPatterns.Providers;

public static class EapExtensions
{
    public static Task<User> GetUserTaskAsync(this EapUserProvider provider, int userId)
    {
        var completion = new TaskCompletionSource<User>(
            TaskCreationOptions.RunContinuationsAsynchronously);

        provider.GetUserCompleted += OnGetUserCompleted;
        provider.GetUserAsync(userId, completion);

        return completion.Task;

        void OnGetUserCompleted(object? sender, GetUserCompletedEventArgs args)
        {
            if (args.UserState != completion)
                return;

            provider.GetUserCompleted -= OnGetUserCompleted;

            if (args.Error is not null)
                completion.SetException(args.Error);
            else if (args.Cancelled)
                completion.SetCanceled();
            else
                completion.SetResult(args.Result);
        }
    }
}
