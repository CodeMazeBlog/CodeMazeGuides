using Microsoft.VisualStudio.TestTools.UnitTesting;
using ProbabilisticProgrammingInCsharpWithInferNET;

namespace ProbabilisticProgrammingInCsharpWithInferNETTests;

[TestClass]
public class CoinTossInferNetEngineTests
{
    [TestMethod]
    public void WhenBothHeadsTrue_ThenSuccess()
    {
        var coinTossInferNetEngine = new CoinTossInferNetEngine();
        coinTossInferNetEngine.TossTheCoins();

        Console.WriteLine($"Probability First Coin Is Heads: {coinTossInferNetEngine.FirstCoinPercentage}%");
        Console.WriteLine($"Probability Second Coin Is Heads: {coinTossInferNetEngine.SecondCoinPercentage}%");
        Console.WriteLine($"Probability Both Coins Are Heads: {coinTossInferNetEngine.BothCoinsPercentage}%");

        Assert.AreEqual(25.0, coinTossInferNetEngine.BothCoinsPercentage, 1e-3);
    }

    [TestMethod]
    public void WhenBothHeadsNotTrue_ThenSuccess()
    {
        var coinTossInferNetEngine = new CoinTossInferNetEngine();
        coinTossInferNetEngine.TossTheCoins(condition: m => m.BothHeads.ObservedValue = false);

        Console.WriteLine($"Probability First Coin Is Heads: {coinTossInferNetEngine.FirstCoinPercentage}%");
        Console.WriteLine($"Probability Second Coin Is Heads: {coinTossInferNetEngine.SecondCoinPercentage}%");
        Console.WriteLine($"Probability Both Coins Are Heads: {coinTossInferNetEngine.BothCoinsPercentage}%");

        Assert.AreEqual(33.33, coinTossInferNetEngine.FirstCoinPercentage, 1e-3);
    }

    [TestMethod]
    [DataRow(7, 10, 0.6667)]
    [DataRow(70, 100, 0.6961)]
    public void WhenTossesAreObserved_ThenHeadsProbabilityIsLearned(int headsCount, int tossCount, double expectedMean)
    {
        var observedTosses = Enumerable.Range(0, tossCount).Select(i => i < headsCount).ToArray();
        var headsProbability = new CoinTossInferNetEngine().LearnHeadsProbability(observedTosses);

        Console.WriteLine($"{headsCount} heads in {tossCount} tosses: {headsProbability}");
        Console.WriteLine($"Standard deviation: {Math.Sqrt(headsProbability.GetVariance()):F4}");
        Console.WriteLine($"Probability that the coin favors tails: {headsProbability.GetProbLessThan(0.5):F6}");

        Assert.AreEqual(expectedMean, headsProbability.GetMean(), 1e-3);
    }
}