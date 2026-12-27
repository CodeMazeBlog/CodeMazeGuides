using DelegateExample;
using DelegateManager = OperationsWithDelegates.OperationManager;
using DelegateOperation = OperationsWithDelegates.Operation;
using SwitchManager = OperationsWithSwitch.OperationManager;
using SwitchOperation = OperationsWithSwitch.Operation;

namespace Tests;

public class DelegatesTests
{
    [Fact]
    public void WhenDelegateExampleRuns_ThenTheDelegateCallsTheMethod()
    {
        var lines = ConsoleRunner.Run("DelegateExample");

        Assert.Equal(["Some example text."], lines);
    }

    [Fact]
    public void WhenFuncAndActionRuns_ThenEveryDelegateCallsItsMethod()
    {
        var lines = ConsoleRunner.Run("FuncAndAction");

        Assert.Equal(["30", "-10", "String parameter to write."], lines);
    }

    [Theory]
    [InlineData("OperationsWithSwitch")]
    [InlineData("OperationsWithDelegates")]
    public void WhenOperationsProgramRuns_ThenItPrintsTheThreeResults(string project)
    {
        var lines = ConsoleRunner.Run(project);

        Assert.Equal(
            ["The result of the operation is 30",
             "The result of the operation is 10",
             "The result of the operation is 200"], lines);
    }

    [Fact]
    public void WhenTwoOperationManagersExist_ThenEachOneUsesItsOwnNumbers()
    {
        var firstManager = new DelegateManager(20, 10);
        var secondManager = new DelegateManager(3, 2);

        Assert.Equal(30, firstManager.Execute(DelegateOperation.Sum));
        Assert.Equal(5, secondManager.Execute(DelegateOperation.Sum));
        Assert.Equal(200, firstManager.Execute(DelegateOperation.Multiply));
        Assert.Equal(6, secondManager.Execute(DelegateOperation.Multiply));
    }

    [Fact]
    public void WhenOperationIsUnknown_ThenBothVersionsReturnMinusOne()
    {
        Assert.Equal(-1, new SwitchManager(20, 10).Execute((SwitchOperation)7));
        Assert.Equal(-1, new DelegateManager(20, 10).Execute((DelegateOperation)7));
    }

    [Fact]
    public void WhenRealResultIsMinusOne_ThenItLooksLikeAnUnknownOperation()
    {
        Assert.Equal(-1, new SwitchManager(10, 11).Execute(SwitchOperation.Subtract));
        Assert.Equal(-1, new DelegateManager(10, 11).Execute(DelegateOperation.Subtract));
    }

    [Fact]
    public void WhenSecondMethodIsAdded_ThenTheDelegateCallsBothInOrder()
    {
        var written = new List<string>();
        void WriteFirst(string text) { written.Add("first " + text); }
        void WriteSecond(string text) { written.Add("second " + text); }

        WriterDelegate writerDelegate = WriteFirst;
        writerDelegate += WriteSecond;

        writerDelegate("call");

        Assert.Equal(["first call", "second call"], written);
    }

    [Fact]
    public void WhenDelegateWithResultHoldsTwoMethods_ThenItReturnsTheLastResult()
    {
        Func<int, int, int> calculate = (a, b) => a + b;
        calculate += (a, b) => a - b;

        Assert.Equal(10, calculate(20, 10));
    }

    [Fact]
    public void WhenMethodHasNoParameters_ThenFuncAndActionWorkToo()
    {
        var called = false;
        Func<int> number = () => 5;
        Action action = () => called = true;

        action();

        Assert.Equal(5, number());
        Assert.True(called);
    }
}
