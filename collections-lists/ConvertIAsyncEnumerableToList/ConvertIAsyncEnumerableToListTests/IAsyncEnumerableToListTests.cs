namespace ConvertIAsyncEnumerableToListTests;

public class IAsyncEnumerableToListTests
{
    [Fact]
    public async Task GivenGetUsersAsListAsync_WhenCalled_ThenReturnsListOfUsers()
    {
        // Act
        var usersList = await AsyncUserListConverter
            .GetUsersAsListAsync(10);

        // Assert
        Assert.NotNull(usersList);
        Assert.Equal(9, usersList.Count);
    }

    [Fact]
    public async Task GivenGetUsersAsListAsyncWithCancellationToken_WhenNotCancelled_ThenReturnsListOfUsers()
    {
        // Arrange
        var cancellationTokenSource = new CancellationTokenSource();
        var cancellationToken = cancellationTokenSource.Token;

        // Act
        var usersList = await AsyncUserListConverter
            .GetUsersAsListAsyncWithCancellationToken(10, cancellationToken);

        // Assert
        Assert.NotNull(usersList);
        Assert.Equal(9, usersList.Count);
    }

    [Fact]
    public async Task GivenGetUsersAsListAsyncWithCancellationToken_WhenCancelled_ThenThrowsTaskCanceledException()
    {
        // Arrange
        var cancellationTokenSource = new CancellationTokenSource();
        var cancellationToken = cancellationTokenSource.Token;
        cancellationTokenSource.Cancel();

        // Act and Assert
        await Assert.ThrowsAsync<TaskCanceledException>(() =>
            AsyncUserListConverter
            .GetUsersAsListAsyncWithCancellationToken(10, cancellationToken));
    }

    [Fact]
    public async Task GivenGetUsersWithAwaitForeachAsync_WhenCalled_ThenMatchesToListAsync()
    {
        // Act
        var fromLoop = await AsyncUserListConverter.GetUsersWithAwaitForeachAsync(10);
        var fromToListAsync = await AsyncUserListConverter.GetUsersAsListAsync(10);

        // Assert
        Assert.Equal(fromToListAsync, fromLoop);
    }

    [Fact]
    public async Task GivenTokenPassedOnlyToToListAsync_WhenCancelled_ThenThrowsTaskCanceledException()
    {
        // Arrange
        using var cancellationTokenSource = new CancellationTokenSource();
        cancellationTokenSource.Cancel();

        // Act and Assert
        await Assert.ThrowsAsync<TaskCanceledException>(async () =>
            await UserPageFetcher
            .GetUsersAsyncWithCancellationToken(10)
            .ToListAsync(cancellationTokenSource.Token));
    }
}
