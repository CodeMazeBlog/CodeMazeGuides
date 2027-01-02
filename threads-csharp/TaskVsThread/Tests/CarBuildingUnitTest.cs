using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace TaskVsThread;

[TestClass]
public class CarBuildingUnitTest
{
    [TestMethod]
    public void GivenBuildingWithThread_WhenSpecificsAreCorrect_ThenProcessSucceeds()
    {
        CarBuildingWithThread.Build(300, 4);
    }

    [TestMethod]
    public async Task GivenBuildingWithTask_WhenSpecificsAreCorrect_ThenProcessSucceeds()
    {
        await CarBuildingWithTask.BuildAsync(300, 4);
    }

    [TestMethod]
    public async Task GivenBuildingWithTask_WhenCarWeighsTooMuch_ThenProcessFails()
    {
        await Assert.ThrowsExactlyAsync<ArgumentException>(() => CarBuildingWithTask.BuildAsync(100, 2));
    }

    [TestMethod]
    public void GivenBuildingWithThread_WhenCarWeighsTooMuch_ThenProcessFails()
    {
        var exception = Assert.ThrowsExactly<ArgumentException>(() => CarBuildingWithThread.Build(100, 2));

        Assert.Contains("CarBuilding.Test(", exception.StackTrace!);
    }
}
