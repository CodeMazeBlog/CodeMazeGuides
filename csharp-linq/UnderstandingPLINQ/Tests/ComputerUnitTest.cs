using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UnderstandingPLINQ;

namespace Tests;

[TestClass]
public class ComputerUnitTest
{
    long GetExecutionTime(string label, Action action)
    {
        var sw = Stopwatch.StartNew();
        action();
        sw.Stop();

        Debug.WriteLine($"{label,-20}: {sw.ElapsedTicks:##,#}");

        return sw.ElapsedTicks;
    }

    async Task<long> GetExecutionTimeAsync(string label, Func<Task> action)
    {
        var sw = Stopwatch.StartNew();
        await action();
        sw.Stop();

        Debug.WriteLine($"{label,-20}: {sw.ElapsedTicks:##,#}");

        return sw.ElapsedTicks;
    }

    IEnumerable<Computer> GetComputers(int count)
    {
        return Enumerable.Range(0, count)
            .Select(i =>
                new Computer()
                {
                    GbRam = (i % 4 + 1) * 8,
                    GbSecondaryMemory = (i % 10 + 1) * 100,
                    MIPS = (i % 10 + 1) * 2000
                });
    }

    [TestMethod]
    public void GivenManyComputers_WhenTestsAreHeavy_ThenPLinqIsFaster()
    {
        var computers = GetComputers(50);
        const int TEST_COUNT = 20;

        var sequentialExecTime = GetExecutionTime("sequential", () =>
        {
            computers.Sum(comp => comp.Test(TEST_COUNT));
        });

        var parallelExecTime = GetExecutionTime("parallel", () =>
        {
            computers.AsParallel().Sum(comp => comp.Test(TEST_COUNT));
        });

        Assert.IsTrue(parallelExecTime < sequentialExecTime);
    }

    [TestMethod]
    public void GivenFewComputers_WhenTestsAreLight_ThenPLinqIsSlower()
    {
        var computers = GetComputers(50);
        const int TEST_COUNT = 0;

        Action sequential = () => computers.Sum(comp => comp.Test(TEST_COUNT));
        Action parallel = () => computers.AsParallel().Sum(comp => comp.Test(TEST_COUNT));

        // untimed warm-up, so JIT cost lands on neither timed run
        sequential();
        parallel();

        var sequentialExecTime = GetExecutionTime("sequential", sequential);
        var parallelExecTime = GetExecutionTime("parallel", parallel);

        Assert.IsTrue(parallelExecTime >= sequentialExecTime);
    }

    [TestMethod]
    public void GivenComputersInGroups_WhenTest_ThenAvoidOverParallelization()
    {
        var computers = GetComputers(100);
        const int GROUP_FROM = 0;
        const int GROUP_TO = 100;

        var overParallelExecTime = GetExecutionTime("over-parallel", () =>
        {
            Parallel.For(GROUP_FROM, GROUP_TO, i =>
            {
                var query = from comp in computers.AsParallel().Where(c => c.GetPrice() > i)
                            select comp.Test(0);
                query.ToList();
            });
        });

        var parallelExecTime = GetExecutionTime("parallel", () =>
        {
            Parallel.For(GROUP_FROM, GROUP_TO, i =>
            {
                var query = from comp in computers.Where(c => c.GetPrice() > i)
                            select comp.Test(0);
                query.ToList();
            });
        });

        // The parallel query might be faster anyway, but creating an unnecessary amount of threads
        // Assert.IsTrue(parallelExecTime < overParallelExecTime);
    }

    [TestMethod]
    public void GivenComputers_WhenRegisteredOneAtATime_ThenParallelizationIsWorse()
    {
        var computers = GetComputers(100);

        Action sequential = () =>
        {
            var query = from comp in computers
                        select comp.RegisterToNetwork();
            query.ToList();
        };
        Action parallel = () =>
        {
            var query = from comp in computers.AsParallel()
                        select comp.RegisterToNetwork();
            query.ToList();
        };

        // untimed warm-up, so JIT cost lands on neither timed run
        sequential();
        parallel();

        var sequentialExecTime = GetExecutionTime("sequential", sequential);
        var parallelExecTime = GetExecutionTime("parallel", parallel);

        Assert.IsTrue(parallelExecTime >= sequentialExecTime);
    }

    [TestMethod]
    public async Task GivenComputers_WhenWePingTheirIP_ThenTasksAreBetterThanPLINQ()
    {
        var computers = GetComputers(20);

        var sequentialExecTime = await GetExecutionTimeAsync("async sequential", async () =>
        {
            var query = await Task.WhenAll(computers.Select(comp => comp.Ping()));
            query.ToList();
        });

        var parallelExecTime = GetExecutionTime("parallel", () =>
        {
            var query = computers.AsParallel().WithExecutionMode(ParallelExecutionMode.ForceParallelism).Select(comp => comp.Ping().Result);
            query.ToList();
        });

        Assert.IsTrue(parallelExecTime >= sequentialExecTime);
    }

    [TestMethod]
    public void GivenComputers_WhenTestedWithDifferentMergeOptions_ThenResponsivenessChanges()
    {
        var computers = GetComputers(5000);
        Func<ParallelMergeOptions, ParallelQuery<int>> buildQuery = (mergeOption) =>
            from comp in computers
                .AsParallel()
                .WithMergeOptions(mergeOption)
            select comp.Test(1);

        var notBufferedQuery = buildQuery(ParallelMergeOptions.NotBuffered);
        var notBufferedExecTime = GetExecutionTime("NotBuffered", () =>
        {
            using var enumerator = notBufferedQuery.GetEnumerator();
            enumerator.MoveNext();
        });

        var autoBufferedQuery = buildQuery(ParallelMergeOptions.AutoBuffered);
        var autoBufferedExecTime = GetExecutionTime("AutoBuffered", () =>
        {
            using var enumerator = autoBufferedQuery.GetEnumerator();
            enumerator.MoveNext();
        });

        var fullyBufferedQuery = buildQuery(ParallelMergeOptions.FullyBuffered);
        var fullyBufferedExecTime = GetExecutionTime("FullyBuffered", () =>
        {
            using var enumerator = fullyBufferedQuery.GetEnumerator();
            enumerator.MoveNext();
        });

        // we cannot assert autoBufferedExecTime < fullyBufferedExecTime because 
        // it depends on the chunk size internally chosen
        Assert.IsTrue(notBufferedExecTime < autoBufferedExecTime);
        Assert.IsTrue(notBufferedExecTime < fullyBufferedExecTime);
    }

    [TestMethod]
    public void GivenComputers_WhenWeCachePreviousResults_ThenMakeSequentialTheSecondTime()
    {
        var cache = new ConcurrentDictionary<(int, int, int), double>();
        var computers = GetComputers(100);

        double GetCachedPrice(Computer comp) =>
            cache.GetOrAdd((comp.GbRam, comp.GbSecondaryMemory, comp.MIPS), _ => comp.GetPrice());

        var prices = computers.AsParallel().Select(GetCachedPrice).ToList();
        var checkedPrices = computers.Select(GetCachedPrice).ToList();

        CollectionAssert.AreEquivalent(prices, checkedPrices);
    }

    [TestMethod]
    public void GivenAParallelQuery_WhenAsSequentialIsCalled_ThenEarlierOperatorsStillRunInParallel()
    {
        var computers = GetComputers(200).ToList();
        var threadIds = new ConcurrentDictionary<int, bool>();

        var prices = computers.AsParallel()
            .WithDegreeOfParallelism(2)
            .Select(comp =>
            {
                threadIds.TryAdd(Environment.CurrentManagedThreadId, true);
                return comp.GetPrice();
            })
            .AsSequential()
            .ToList();

        Assert.AreEqual(computers.Count, prices.Count);
        Assert.IsTrue(threadIds.Count > 1 || Environment.ProcessorCount == 1);
    }

    [TestMethod]
    public void GivenAParallelFilter_WhenRegistrationRunsAfterAsSequential_ThenOneThreadRegisters()
    {
        var computers = GetComputers(100).ToList();
        var registeringThreads = new ConcurrentDictionary<int, bool>();

        var registeredIps = computers.AsParallel()
            .Where(comp => comp.GetPrice() < 300)
            .AsSequential()
            .Select(comp =>
            {
                registeringThreads.TryAdd(Environment.CurrentManagedThreadId, true);
                return comp.RegisterToNetwork();
            })
            .ToList();

        var expectedCount = computers.Count(comp => comp.GetPrice() < 300);
        Assert.AreEqual(expectedCount, registeredIps.Count);
        Assert.AreEqual(1, registeringThreads.Count);
    }

    [TestMethod]
    public void GivenComputers_WhenWeNeedTheSameOrder_ThenUseAsOrdered()
    {
        var computers = GetComputers(500);

        var parallelOrderedQuery = from comp in computers.AsParallel().AsOrdered()
                                   select comp.GetPrice();
        var sequentialQuery = from comp in computers
                              select comp.GetPrice();

        CollectionAssert.AreEqual(parallelOrderedQuery.ToList(), sequentialQuery.ToList());
    }

    [TestMethod]
    public void GivenComputersDuringTest_WhenThereIsTimeLimit_ThenCancelTheQueryInAdvanced()
    {
        var computers = GetComputers(500);
        using var cts = new CancellationTokenSource();
        cts.CancelAfter(TimeSpan.FromSeconds(1));

        var query = from comp in computers.AsParallel().WithCancellation(cts.Token)
                    select comp.Test(100);

        Assert.ThrowsExactly<OperationCanceledException>(() => query.ToList());
    }

    [TestMethod]
    public void GivenComputers_WhenManyExceptionsOccur_ThenCatchAggregateExc()
    {
        var computers = GetComputers(50);

        var query = computers.AsParallel().Select(comp =>
        {
            var price = comp.GetPrice();
            if (price > 200)
                throw new ArgumentOutOfRangeException(nameof(price), price, $"Price ({price}) should be lower than 200");

            return comp.Test(1);
        });

        try
        {
            query.ToList();
            Assert.Fail();
        }
        catch (AggregateException exc)
        {
            exc.Handle(ex => ex is ArgumentOutOfRangeException);
        }
    }

    [TestMethod]
    public void GivenComputers_WhenPutOnMarket_ThenTheyAreReadyForMarket()
    {
        var computers = GetComputers(500).ToArray();
        var query = from comp in computers.AsParallel()
                    select (comp, comp.Test(0));

        query.ForAll(elem => elem.Item1.PutOnTheMarket());

        Assert.IsTrue(computers.All(comp => comp.IsReadyForMarket));
    }
}