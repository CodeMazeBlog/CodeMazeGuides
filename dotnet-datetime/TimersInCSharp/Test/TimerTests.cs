using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Diagnostics;
using System.IO;
using System.Text.RegularExpressions;
using System.Timers;
using Thread = System.Threading.Thread;

namespace Test
{
    [TestClass]
    public class TimerTests
    {
        [TestMethod]
        public void WhenTimerSetUpWithMethodHandler_TimedEventFired()
        {
            var regex = new Regex("Elapsed event at");
            var sw = new StringWriter();
            Console.SetOut(sw);

            using var timer = new Timer(100);
            timer.Elapsed += OnEventExecution;
            timer.Start();

            Thread.Sleep(300);
            Assert.IsTrue(regex.Matches(sw.ToString()).Count >= 1);
        }

        public void OnEventExecution(object? sender, ElapsedEventArgs eventArgs)
        {
            Console.WriteLine($"Elapsed event at {eventArgs.SignalTime:G}");
        }

        [TestMethod]
        public void WhenTimerSetUp_TimedEventFired()
        {
            var regex = new Regex("Elapsed event at");
            var sw = new StringWriter();

            using var timer = new Timer(100);
            timer.Elapsed += (sender, eventArgs) =>
            {
                sw.WriteLine($"Elapsed event at {eventArgs.SignalTime:G}");
            };

            timer.Start();

            Thread.Sleep(300);
            Assert.IsTrue(regex.Matches(sw.ToString()).Count > 1);
        }

        [TestMethod]
        public void WhenTimerSetUpWithAutoResetFalse_TimedEventFired()
        {
            var regex = new Regex("Elapsed event at");
            var sw = new StringWriter();

            using var timer = new Timer(100);
            timer.AutoReset = false;
            timer.Elapsed += (sender, eventArgs) =>
            {
                sw.WriteLine($"Elapsed event at {eventArgs.SignalTime:G}");
            };

            timer.Start();

            Thread.Sleep(300);
            Assert.IsTrue(regex.Matches(sw.ToString()).Count == 1);
        }

        [TestMethod]
        public void WhenTimerSetUpWithAsyncHandler_TimedEventFired()
        {
            var regex = new Regex("Elapsed event at");
            var sw = new StringWriter();

            using var timer = new Timer(100);
            timer.Elapsed += async (sender, eventArgs) =>
            {
                await sw.WriteLineAsync($"Elapsed event at {eventArgs.SignalTime:G}");
            };

            timer.Start();

            Thread.Sleep(300);
            Assert.IsTrue(regex.Matches(sw.ToString()).Count >= 1);
        }

        [TestMethod]
        public void WhenTimerHandlerCausesException_ExceptionIsNotThrown()
        {
            var regex = new Regex("Elapsed event at");
            var sw = new StringWriter();

            using var timer = new Timer(100);
            timer.Elapsed += (sender, eventArgs) =>
            {
                sw.WriteLine($"Elapsed event at {eventArgs.SignalTime:G}");
                throw new Exception();
            };

            timer.Start();
            Thread.Sleep(300);

            // The timer swallowed the first exception and kept raising Elapsed.
            Assert.IsTrue(regex.Matches(sw.ToString()).Count > 1);
        }

        [TestMethod]
        public void WhenHandlerOutlastsInterval_HandlersOverlap()
        {
            var gate = new object();
            var running = 0;
            var maxRunning = 0;

            using var timer = new Timer(50);
            timer.Elapsed += (sender, eventArgs) =>
            {
                lock (gate)
                {
                    running++;
                    maxRunning = Math.Max(maxRunning, running);
                }

                Thread.Sleep(200);

                lock (gate)
                {
                    running--;
                }
            };

            timer.Start();
            Thread.Sleep(600);
            timer.Stop();

            lock (gate)
            {
                Assert.IsTrue(maxRunning > 1);
            }
        }

        [TestMethod]
        public void WhenAutoResetIsFalseAndHandlerRestartsTimer_HandlersNeverOverlap()
        {
            var gate = new object();
            var running = 0;
            var maxRunning = 0;
            var runs = 0;

            using var timer = new Timer(50);
            timer.AutoReset = false;
            timer.Elapsed += (sender, eventArgs) =>
            {
                try
                {
                    lock (gate)
                    {
                        running++;
                        runs++;
                        maxRunning = Math.Max(maxRunning, running);
                    }

                    Thread.Sleep(200);

                    lock (gate)
                    {
                        running--;
                    }
                }
                finally
                {
                    timer.Start();
                }
            };

            timer.Start();
            Thread.Sleep(800);

            lock (gate)
            {
                Assert.IsTrue(runs > 1);
                Assert.AreEqual(1, maxRunning);
            }
        }

        [TestMethod]
        public void WhenThreadingTimerPeriodIsInfinite_CallbackRunsOnce()
        {
            var count = 0;

            using var timer = new System.Threading.Timer(
                callback: _ => System.Threading.Interlocked.Increment(ref count),
                state: null,
                dueTime: TimeSpan.FromMilliseconds(50),
                period: System.Threading.Timeout.InfiniteTimeSpan);

            Thread.Sleep(300);
            Assert.AreEqual(1, System.Threading.Volatile.Read(ref count));
        }

        [TestMethod]
        public void WhenStopWatchUsed_TimeMeasured()
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();

            Thread.Sleep(100);

            stopwatch.Stop();

            Console.WriteLine($"Total milliseconds: {stopwatch.Elapsed.TotalMilliseconds:F4}");
            Console.WriteLine($"Total seconds: {stopwatch.Elapsed.TotalSeconds:F4}");
            Console.WriteLine($"Total minutes: {stopwatch.Elapsed.TotalMinutes:F4}");

            Assert.IsTrue(stopwatch.Elapsed.TotalMilliseconds > 0);
        }
    }
}
