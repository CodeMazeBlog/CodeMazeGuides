namespace LockingMechanismInCSharp
{
    public static class SpinLockClass
    {
        private static int _counter;
        private static SpinLock spinLock = new();

        public static int Execute()
        {
            var thread1 = new Thread(IncrementCounter);
            var thread2 = new Thread(IncrementCounter);
            var thread3 = new Thread(IncrementCounter);

            thread1.Start();
            thread2.Start();
            thread3.Start();

            thread1.Join();
            thread2.Join();
            thread3.Join();

            return _counter;
        }

        private static void IncrementCounter()
        {
            var lockTaken = false;

            try
            {
                spinLock.Enter(ref lockTaken);

                for (var cnt = 0; cnt < 100000; cnt++)
                {
                    _counter++;
                }
            }
            finally
            {
                if (lockTaken)
                {
                    spinLock.Exit();
                }
            }
        }
    }
}