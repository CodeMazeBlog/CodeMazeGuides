using Microsoft.ML.Probabilistic.Distributions;
using Microsoft.ML.Probabilistic.Models;

namespace ProbabilisticProgrammingInCsharpWithInferNET;

public class CoinTossInferNetEngine
{
    private readonly InferenceEngine _inferenceEngine = new()
    {
        ShowProgress = false,
        Compiler = { WriteSourceFiles = false }
    };

    private static Variable<bool> IsHeads => Variable.Bernoulli(0.5);

    public Variable<bool> FirstHeads { get; private set; } = null!;
    public Variable<bool> SecondHeads { get; private set; } = null!;
    public Variable<bool> BothHeads { get; private set; } = null!;

    public double FirstCoinPercentage { get; private set; }
    public double SecondCoinPercentage { get; private set; }
    public double BothCoinsPercentage { get; private set; }

    public void TossTheCoins(Action<CoinTossInferNetEngine>? condition = null)
    {
        FirstHeads = IsHeads;
        SecondHeads = IsHeads;
        BothHeads = FirstHeads & SecondHeads;

        condition?.Invoke(this);

        FirstCoinPercentage = Math.Round(100.0 * _inferenceEngine.Infer<Bernoulli>(FirstHeads).GetProbTrue(), 2);
        SecondCoinPercentage = Math.Round(100.0 * _inferenceEngine.Infer<Bernoulli>(SecondHeads).GetProbTrue(), 2);
        BothCoinsPercentage = Math.Round(100.0 * _inferenceEngine.Infer<Bernoulli>(BothHeads).GetProbTrue(), 2);
    }

    public Beta LearnHeadsProbability(bool[] observedTosses)
    {
        var headsProbability = Variable.Beta(1, 1);
        var tosses = Variable.Observed(observedTosses);
        var toss = tosses.Range;
        tosses[toss] = Variable.Bernoulli(headsProbability).ForEach(toss);

        return _inferenceEngine.Infer<Beta>(headsProbability);
    }
}