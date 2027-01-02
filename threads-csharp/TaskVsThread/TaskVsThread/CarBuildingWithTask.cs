namespace TaskVsThread;

public class CarBuildingWithTask : CarBuilding
{
    public static async Task BuildAsync(int horsePower, int suspensionCount)
    {
        var carBuilding = new CarBuildingWithTask();

        var bodyTask = Task.Run(() => carBuilding.BuildBody(100, 5, 2));
        var engineTask = Task.Run(() => carBuilding.BuildEngine(horsePower));

        var paintingTask = bodyTask.ContinueWith(
            task => carBuilding.Paint("red", task.Result.Width * task.Result.Length),
            TaskContinuationOptions.OnlyOnRanToCompletion
        );

        var suspensionTasks = Enumerable
            .Range(0, suspensionCount)
            .Select(_ => Task.Run(() => carBuilding.BuildSuspension(40)));
        Suspension[] suspensions = await Task.WhenAll(suspensionTasks);

        var body = await bodyTask;
        var engine = await engineTask;
        await Task.Run(() => carBuilding.Test(body, suspensions, engine));

        await paintingTask;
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
