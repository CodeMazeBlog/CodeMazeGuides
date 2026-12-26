using Moq;

namespace ShortCircuitEvaluationWithAsyncAwaitTests;

public class ShortCircuitEvaluationWithAsyncAwaitTest
{
    private Mock<IUtility> _utilityMock;

    [SetUp]
    public void Setup()
    {
        _utilityMock = new Mock<IUtility>();

        _utilityMock.Setup(utility => utility.FirstCondition()).Returns(true);
        _utilityMock.Setup(utility => utility.FirstConditionAsync()).ReturnsAsync(true);
        _utilityMock.Setup(utility => utility.SecondCondition()).Returns(false);
        _utilityMock.Setup(utility => utility.SecondConditionAsync()).ReturnsAsync(false);
    }

    [Test]
    public void GivenConditionalAnd_WhenLeftSideIsFalse_ThenRightSideIsSkipped()
    {
        var utility = _utilityMock.Object;
        var result = false;

        if (utility.SecondCondition() && utility.FirstCondition())
        {
            result = true;
        }

        Assert.That(result, Is.False);
        _utilityMock.Verify(utility => utility.SecondCondition(), Times.Once());
        _utilityMock.Verify(utility => utility.FirstCondition(), Times.Never());
    }

    [Test]
    public void GivenLogicalAnd_WhenLeftSideIsFalse_ThenRightSideIsEvaluated()
    {
        var utility = _utilityMock.Object;
        var result = false;

        if (utility.SecondCondition() & utility.FirstCondition())
        {
            result = true;
        }

        Assert.That(result, Is.False);
        _utilityMock.Verify(utility => utility.SecondCondition(), Times.Once());
        _utilityMock.Verify(utility => utility.FirstCondition(), Times.Once());
    }

    [Test]
    public void GivenConditionalOr_WhenLeftSideIsTrue_ThenRightSideIsSkipped()
    {
        var utility = _utilityMock.Object;
        var result = false;

        if (utility.FirstCondition() || utility.SecondCondition())
        {
            result = true;
        }

        Assert.That(result, Is.True);
        _utilityMock.Verify(utility => utility.FirstCondition(), Times.Once());
        _utilityMock.Verify(utility => utility.SecondCondition(), Times.Never());
    }

    [Test]
    public void GivenLogicalOr_WhenLeftSideIsTrue_ThenRightSideIsEvaluated()
    {
        var utility = _utilityMock.Object;
        var result = false;

        if (utility.FirstCondition() | utility.SecondCondition())
        {
            result = true;
        }

        Assert.That(result, Is.True);
        _utilityMock.Verify(utility => utility.FirstCondition(), Times.Once());
        _utilityMock.Verify(utility => utility.SecondCondition(), Times.Once());
    }

    [Test]
    public async Task GivenAsyncConditionalAnd_WhenLeftSideIsFalse_ThenRightSideIsSkipped()
    {
        var utility = _utilityMock.Object;
        var result = false;

        if (await utility.SecondConditionAsync() && await utility.FirstConditionAsync())
        {
            result = true;
        }

        Assert.That(result, Is.False);
        _utilityMock.Verify(utility => utility.SecondConditionAsync(), Times.Once());
        _utilityMock.Verify(utility => utility.FirstConditionAsync(), Times.Never());
    }

    [Test]
    public async Task GivenExpandedAsyncAnd_WhenLeftSideIsFalse_ThenRightSideIsSkipped()
    {
        var utility = _utilityMock.Object;
        var result = false;

        bool secondCondition = await utility.SecondConditionAsync();
        if (secondCondition)
        {
            bool firstCondition = await utility.FirstConditionAsync();
            if (firstCondition)
            {
                result = true;
            }
        }

        Assert.That(result, Is.False);
        _utilityMock.Verify(utility => utility.SecondConditionAsync(), Times.Once());
        _utilityMock.Verify(utility => utility.FirstConditionAsync(), Times.Never());
    }

    [Test]
    public async Task GivenAsyncLogicalAnd_WhenLeftSideIsFalse_ThenRightSideIsEvaluated()
    {
        var utility = _utilityMock.Object;
        var result = false;

        if (await utility.SecondConditionAsync() & await utility.FirstConditionAsync())
        {
            result = true;
        }

        Assert.That(result, Is.False);
        _utilityMock.Verify(utility => utility.SecondConditionAsync(), Times.Once());
        _utilityMock.Verify(utility => utility.FirstConditionAsync(), Times.Once());
    }

    [Test]
    public async Task GivenAsyncConditionalOr_WhenLeftSideIsTrue_ThenRightSideIsSkipped()
    {
        var utility = _utilityMock.Object;
        var result = false;

        if (await utility.FirstConditionAsync() || await utility.SecondConditionAsync())
        {
            result = true;
        }

        Assert.That(result, Is.True);
        _utilityMock.Verify(utility => utility.FirstConditionAsync(), Times.Once());
        _utilityMock.Verify(utility => utility.SecondConditionAsync(), Times.Never());
    }

    [Test]
    public async Task GivenAsyncLogicalOr_WhenLeftSideIsTrue_ThenRightSideIsEvaluated()
    {
        var utility = _utilityMock.Object;
        var result = false;

        if (await utility.FirstConditionAsync() | await utility.SecondConditionAsync())
        {
            result = true;
        }

        Assert.That(result, Is.True);
        _utilityMock.Verify(utility => utility.FirstConditionAsync(), Times.Once());
        _utilityMock.Verify(utility => utility.SecondConditionAsync(), Times.Once());
    }

    [Test]
    public async Task GivenTasksStartedFirst_WhenLeftSideIsFalse_ThenBothMethodsAreCalled()
    {
        var utility = _utilityMock.Object;
        var result = false;

        var leftTask = utility.SecondConditionAsync();
        var rightTask = utility.FirstConditionAsync();

        if (await leftTask && await rightTask)
        {
            result = true;
        }

        Assert.That(result, Is.False);
        _utilityMock.Verify(utility => utility.SecondConditionAsync(), Times.Once());
        _utilityMock.Verify(utility => utility.FirstConditionAsync(), Times.Once());
    }

    [Test]
    public async Task GivenWhenAll_WhenLeftSideIsFalse_ThenBothMethodsAreCalled()
    {
        var utility = _utilityMock.Object;
        var result = false;

        bool[] results = await Task.WhenAll(
            utility.SecondConditionAsync(),
            utility.FirstConditionAsync());

        if (results[0] && results[1])
        {
            result = true;
        }

        Assert.That(result, Is.False);
        _utilityMock.Verify(utility => utility.SecondConditionAsync(), Times.Once());
        _utilityMock.Verify(utility => utility.FirstConditionAsync(), Times.Once());
    }

    [Test]
    public async Task GivenTasksStartedFirst_WhenRightTaskFails_ThenOnlyWhenAllThrows()
    {
        _utilityMock.Setup(utility => utility.FirstConditionAsync())
            .ThrowsAsync(new InvalidOperationException());
        var utility = _utilityMock.Object;

        await Assert.DoesNotThrowAsync(async () =>
        {
            var leftTask = utility.SecondConditionAsync();
            var rightTask = utility.FirstConditionAsync();

            _ = await leftTask && await rightTask;
        });

        await Assert.ThrowsAsync<InvalidOperationException>(async () =>
            await Task.WhenAll(utility.SecondConditionAsync(), utility.FirstConditionAsync()));
    }

    [Test]
    public void GivenNullableBool_WhenValueIsNull_ThenConditionIsFalse()
    {
        bool? isActive = null;
        var hasLicense = true;
        var result = false;

        if (isActive == true && hasLicense)
        {
            result = true;
        }

        Assert.That(result, Is.False);
    }
}
