using System.ComponentModel;
using AsynchronousProgrammingPatterns.Services;
using AsynchronousProgrammingPatterns.Services.Models;

namespace AsynchronousProgrammingPatterns.Providers;

public class EapUserProvider
{
    private readonly SendOrPostCallback _operationFinished;
    private readonly UserService _userService;

    public EapUserProvider()
    {
        _operationFinished = ProcessOperationFinished;
        _userService = new UserService();
    }

    public User GetUser(int userId) => _userService.GetUser(userId);

    public event EventHandler<GetUserCompletedEventArgs>? GetUserCompleted;

    public void GetUserAsync(int userId) => GetUserAsync(userId, null);

    public void GetUserAsync(int userId, object? userState)
    {
        AsyncOperation operation = AsyncOperationManager.CreateOperation(userState);

        ThreadPool.QueueUserWorkItem(_ =>
        {
            GetUserCompletedEventArgs args;
            try
            {
                var user = GetUser(userId);
                args = new GetUserCompletedEventArgs(null, false, userState, user);
            }
            catch (Exception e)
            {
                args = new GetUserCompletedEventArgs(e, false, userState, null);
            }

            operation.PostOperationCompleted(_operationFinished, args);
        });
    }

    private void ProcessOperationFinished(object? state)
    {
        var args = (GetUserCompletedEventArgs)state!;

        GetUserCompleted?.Invoke(this, args);
    }
}
