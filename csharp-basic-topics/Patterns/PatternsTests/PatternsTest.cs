using System.Runtime.CompilerServices;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Patterns;
using static Patterns.Program;

namespace PatternsTests;

[TestClass]
public class PatternsTest
{
    private sealed class Horse : Animal
    {
        public override Animal CreateClone() => new Horse();
    }

    [TestMethod]
    public void WhenCallingMatchTypePattern_ThenExpectedString()
    {
        Assert.AreEqual("Meow", MatchTypePattern(new Cat()));
        Assert.AreEqual("Bark", MatchTypePattern(new Dog()));
        Assert.AreEqual("Please Provide A Non-Null Animal Object!", MatchTypePattern(null));
    }

    [TestMethod]
    public void WhenMatchingUnlistedAnimal_ThenMessageNamesItsType()
    {
        Assert.AreEqual("Unknown Animal Horse!", MatchTypePattern(new Horse()));
    }

    [TestMethod]
    public void WhenCallingMatchConstantPattern_ThenExpectedString()
    {
        Assert.AreEqual("Dog", MatchConstantPattern("Bark"));
        Assert.AreEqual("Unknown Animal Message bark!", MatchConstantPattern("bark"));
    }

    [TestMethod]
    [DataRow(1, "Less than one thousand animals")]
    [DataRow(1000, "Greater than or equal to one thousand animals")]
    public void WhenCallingMatchRelationalPattern_ThenExpectedString(int count, string expected)
    {
        Assert.AreEqual(expected, MatchRelationalPattern(count));
    }

    [TestMethod]
    [DataRow(-1, "Unborn animal")]
    [DataRow(0, "Baby animal")]
    [DataRow(4, "Baby animal")]
    [DataRow(5, "Child animal")]
    [DataRow(13, "Child animal")]
    [DataRow(19, "Teenage animal")]
    [DataRow(20, "Adult animal")]
    [DataRow(60, "Senior animal")]
    public void WhenCallingMatchLogicalPattern_ThenExpectedString(int age, string expected)
    {
        Assert.AreEqual(expected, MatchLogicalPattern(age));
    }

    [TestMethod]
    public void WhenCallingMatchPropertyPattern_ThenOnlyAnUnclonedDogMatches()
    {
        var clonedDog = new Dog();
        clonedDog.CreateClone();

        Assert.IsTrue(MatchPropertyPattern(new Dog()));
        Assert.IsFalse(MatchPropertyPattern(clonedDog));
        Assert.IsFalse(MatchPropertyPattern(new Cat()));
        Assert.IsFalse(MatchPropertyPattern(null));
    }

    [TestMethod]
    public void WhenCallingMatchPositionalPattern_ThenExpectedString()
    {
        Assert.AreEqual("Unhealthy adult animal weight", MatchPositionalPattern(50, 10000));
        Assert.AreEqual("Healthy young animal weight", MatchPositionalPattern(20, 50));
    }

    [TestMethod]
    public void WhenMatchingRecordByPosition_ThenDeconstructedValuesAreCompared()
    {
        Assert.IsTrue(new Kennel("Oslo", 12) is (_, > 10));
        Assert.IsFalse(new Kennel("Oslo", 10) is (_, > 10));
    }

    [TestMethod]
    public void WhenCallingMatchVarPattern_ThenTrue()
    {
        Assert.IsTrue(MatchVarPattern(new Dog()));
    }

    [TestMethod]
    [DataRow(new string[0], "No animals")]
    [DataRow(new[] { "Cat" }, "Only a Cat")]
    [DataRow(new[] { "Dog", "Cat" }, "The dog goes first")]
    [DataRow(new[] { "Cat", "Dog", "Horse" }, "From Cat to Horse")]
    public void WhenCallingMatchListPattern_ThenExpectedString(string[] animals, string expected)
    {
        Assert.AreEqual(expected, MatchListPattern(animals));
    }

    [TestMethod]
    public void WhenNoArmMatches_ThenSwitchExpressionExceptionIsThrown()
    {
        Assert.ThrowsExactly<SwitchExpressionException>(() => MatchWithoutNullArm(null));
    }

    [TestMethod]
    public void WhenDescribingVisit_ThenExpectedString()
    {
        Assert.AreEqual("Checkup for Tom", DescribeVisit(new Checkup("Tom")));
        Assert.AreEqual("Rex gets a rabies shot", DescribeVisit(new Vaccination("Rex", "rabies")));
    }
}
