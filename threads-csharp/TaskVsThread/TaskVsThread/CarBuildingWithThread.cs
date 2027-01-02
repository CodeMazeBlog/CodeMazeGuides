using System.Collections.Concurrent;
using System.Runtime.ExceptionServices;

namespace TaskVsThread;

public class CarBuildingWithThread : CarBuilding
{
    public static void Build(int horsePower, int suspensionCount)
    {
        var carBuilding = new CarBuildingWithThread();

        Body body = null!;
        var bodyThread = new Thread(() =>
        {
            body = carBuilding.BuildBody(100, 5, 2);
        });
        bodyThread.Start();

        Engine engine = null!;
        var engineThread = new Thread(() =>
        {
            engine = carBuilding.BuildEngine(horsePower);
        });
        engineThread.Start();

        var suspensions = new ConcurrentBag<Suspension>();
        var suspensionThreads = Enumerable
            .Range(0, suspensionCount)
            .Select(_ =>
            {
                var t = new Thread(() =>
                {
                    suspensions.Add(carBuilding.BuildSuspension(40));
                });
                t.Start();
                return t;
            })
            .ToList();

        bodyThread.Join();
        Painting painting = null!;
        var paintingThread = new Thread(() =>
        {
            painting = carBuilding.Paint("red", body.Width * body.Length);
        });
        paintingThread.Start();

        foreach (var suspThread in suspensionThreads)
            suspThread.Join();
        engineThread.Join();

        ExceptionDispatchInfo? thrownException = null;
        var testing = new Thread(() =>
        {
            try
            {
                carBuilding.Test(body, suspensions, engine);
            }
            catch (Exception exc)
            {
                thrownException = ExceptionDispatchInfo.Capture(exc);
            }
        });
        testing.Start();

        testing.Join();
        paintingThread.Join();
        thrownException?.Throw();
    }

    protected override Body BuildBody(int weight, int length, int width)
    {
        Thread.Sleep(BODY_BUILD_TIME);
        return base.BuildBody(weight, length, width);
    }

    protected override Engine BuildEngine(int horsePower)
    {
        Thread.Sleep(ENGINE_BUILD_TIME);
        return base.BuildEngine(horsePower);
    }

    protected override Suspension BuildSuspension(int supportedKg)
    {
        Thread.Sleep(SUSPENSION_BUILD_TIME);
        return base.BuildSuspension(supportedKg);
    }

    protected override Painting Paint(string color, int bodyArea)
    {
        Thread.Sleep(PAINTING_TIME);
        return base.Paint(color, bodyArea);
    }

    protected override void Test(Body body, IEnumerable<Suspension> suspensions, Engine engine)
    {
        Thread.Sleep(TESTING_TIME);
        base.Test(body, suspensions, engine);
    }
}
