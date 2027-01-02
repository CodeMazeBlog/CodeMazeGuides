using System.ComponentModel;
using AsynchronousProgrammingPatterns.Services.Models;

namespace AsynchronousProgrammingPatterns.Providers;

public class GetUserCompletedEventArgs : AsyncCompletedEventArgs
{
    private readonly User? _result;

    public User Result
    {
        get
        {
            RaiseExceptionIfNecessary();
            return _result!;
        }
    }

    public GetUserCompletedEventArgs(Exception? error, bool cancelled, object? userState, User? user)
        : base(error, cancelled, userState)
    {
        _result = user;
    }
}
