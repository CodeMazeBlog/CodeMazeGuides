namespace LockingMechanismInCSharp
{
    public static class SemaphoreSlimClass
    {
        private static int _counter;
        private static readonly SemaphoreSlim _semaphore = new(1, 1);

        public static async Task<int> ExecuteAsync()
        {
            await Task.WhenAll(IncrementCounterAsync(), IncrementCounterAsync(), IncrementCounterAsync());

            return _counter;
        }

        private static async Task IncrementCounterAsync()
        {
            await _semaphore.WaitAsync();

            try
            {
                for (var cnt = 0; cnt < 100000; cnt++)
                {
                    _counter++;
                }

                await Task.Delay(100);
            }
            finally
            {
                _semaphore.Release();
            }
        }
    }
}