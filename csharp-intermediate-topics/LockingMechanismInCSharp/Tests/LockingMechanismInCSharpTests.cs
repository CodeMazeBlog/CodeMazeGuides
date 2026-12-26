using LockingMechanismInCSharp;

namespace Tests
{
    [TestClass]
    public class LockingMechanismInCSharpTests
    {
        [TestMethod]
        public void WhenMultithreadWithInterlockedClass_ThenCorrectResultOfIncrements()
        {
            var result = InterlockedClass.Execute();

            Assert.AreEqual(300000, result);
        }

        [TestMethod]
        public void WhenMultithreadWithLockStatement_ThenCorrectResultOfIncrements()
        {
            var result = LockStatement.Execute();

            Assert.AreEqual(300000, result);
        }

        [TestMethod]
        public void WhenMultithreadWithLockClass_ThenCorrectResultOfIncrements()
        {
            var result = LockClass.Execute();

            Assert.AreEqual(300000, result);
        }

        [TestMethod]
        public void WhenMultithreadWithMonitorClass_ThenCorrectResultOfIncrements()
        {
            var result = MonitorClass.Execute();

            Assert.AreEqual(300000, result);
        }

        [TestMethod]
        public void WhenMultithreadWithMutexClass_ThenCorrectResultOfIncrements()
        {
            var result = MutexClass.Execute();

            Assert.AreEqual(300000, result);
        }

        [TestMethod]
        public void WhenMultithreadWithSpinLock_ThenCorrectResultOfIncrements()
        {
            var result = SpinLockClass.Execute();

            Assert.AreEqual(300000, result);
        }

        [TestMethod]
        public void WhenMultithreadWithReaderWriterSlimLock_ThenCorrectResultOfIncrements()
        {
            var result = ReaderWriterLockSlimClass.Execute();

            Assert.AreEqual(30, result);
        }

        [TestMethod]
        public async Task WhenAsyncWithSemaphoreSlimClass_ThenCorrectResultOfIncrements()
        {
            var result = await SemaphoreSlimClass.ExecuteAsync();

            Assert.AreEqual(300000, result);
        }
    }
}