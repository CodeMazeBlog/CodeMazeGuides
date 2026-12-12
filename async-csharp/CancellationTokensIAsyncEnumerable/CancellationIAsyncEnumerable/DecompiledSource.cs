// GetAsyncEnumerator of the compiler-generated state machine for GetIndefinitelyRunningRangeAsync,
// decompiled from a net11.0 Debug build with: ilspycmd -lv CSharp7_3 CancellationIAsyncEnumerable.dll
// The C# 7.3 language setting shows the state machine instead of the async iterator.
// The state machine name (d__5) is chosen by the compiler. This file is not compiled.

// Build without [EnumeratorCancellation] on the cancellationToken parameter:

[DebuggerHidden]
IAsyncEnumerator<int> IAsyncEnumerable<int>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken))
{
    <GetIndefinitelyRunningRangeAsync>d__5 obj;
    if (<>1__state == -2 && <>l__initialThreadId == Environment.CurrentManagedThreadId)
    {
        <>1__state = -3;
        <>t__builder = AsyncIteratorMethodBuilder.Create();
        <>w__disposeMode = false;
        obj = this;
    }
    else
    {
        obj = new <GetIndefinitelyRunningRangeAsync>d__5(-3);
    }
    obj.cancellationToken = <>3__cancellationToken;
    return obj;
}

// Build with [EnumeratorCancellation] on the cancellationToken parameter (as in Program.cs):

[DebuggerHidden]
IAsyncEnumerator<int> IAsyncEnumerable<int>.GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken))
{
    <GetIndefinitelyRunningRangeAsync>d__5 obj;
    if (<>1__state == -2 && <>l__initialThreadId == Environment.CurrentManagedThreadId)
    {
        <>1__state = -3;
        <>t__builder = AsyncIteratorMethodBuilder.Create();
        <>w__disposeMode = false;
        obj = this;
    }
    else
    {
        obj = new <GetIndefinitelyRunningRangeAsync>d__5(-3);
    }
    if (<>3__cancellationToken.Equals(default))
    {
        obj.cancellationToken = cancellationToken;
    }
    else if (cancellationToken.Equals(<>3__cancellationToken) || cancellationToken.Equals(default))
    {
        obj.cancellationToken = <>3__cancellationToken;
    }
    else
    {
        <>x__combinedTokens = CancellationTokenSource.CreateLinkedTokenSource(<>3__cancellationToken, cancellationToken);
        obj.cancellationToken = <>x__combinedTokens.Token;
    }
    return obj;
}
