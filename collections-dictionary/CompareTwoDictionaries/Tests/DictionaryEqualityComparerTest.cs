using CompareTwoDictionaries;

namespace Tests;

public class DictionaryEqualityComparerTest
{
    private static readonly Dictionary<int, string> _dict1
         = new()
         {
            {1, "Rosary Ogechi"},
            {2, "Clare Chiamaka"}
         };

    private static readonly Dictionary<int, string> _dict2
         = new()
         {
            {1, "Rosary Ogechi"},
            {2, "Clare Chiamaka"}
         };

    private static readonly Dictionary<int, string> _dict3
         = new()
         {
            {1, "Rosary Ogechi"},
            {2, "Clare Chiamaka"}
         };

    private static readonly Dictionary<int, string> _dict4
        = new()
        {
            {1, "Clare Ogechi"},
            {2, "Rosary Chiamaka"}
        };

    private static readonly Dictionary<int, string> _reversedOrder
        = new()
        {
            {2, "Clare Chiamaka"},
            {1, "Rosary Ogechi"}
        };

    private static readonly Dictionary<int, string> _otherKey
        = new()
        {
            {1, "Rosary Ogechi"},
            {3, "Clare Chiamaka"}
        };

    private static readonly Dictionary<int, string?> _withValue = new() { { 1, "Rosary Ogechi" } };
    private static readonly Dictionary<int, string?> _withNull = new() { { 1, null } };
    private static readonly Dictionary<int, string?> _withNullToo = new() { { 1, null } };

    [Fact]
    public void WhenUseSequenceEqualsIsCalledWithEqualDictionaries_ThenReturnsTrue()
    {
        Assert.True(DictionaryEqualityComparer.UseSequenceEqual(_dict1, _dict2));
    }

    [Fact]
    public void WhenUseEnumerableAllIsCalledWithEqualDictionaries_ThenReturnsTrue()
    {
        Assert.True(DictionaryEqualityComparer.UseEnumerableAll(_dict1, _dict2));
    }

    [Fact]
    public void WhenUseForeachLoopIsCalledWithEqualDictionaries_ThenReturnsTrue()
    {
        Assert.True(DictionaryEqualityComparer.UseForeachLoop(_dict1, _dict2));
    }

    [Fact]
    public void WhenUseSequenceEqualsIsCalledWithUnEqualDictionaries_ThenReturnsFalse()
    {
        Assert.False(DictionaryEqualityComparer.UseSequenceEqual(_dict3, _dict4));
    }

    [Fact]
    public void WhenUseEnumerableAllIsCalledWithUnEqualDictionaries_ThenReturnsFalse()
    {
        Assert.False(DictionaryEqualityComparer.UseEnumerableAll(_dict3, _dict4));
    }

    [Fact]
    public void WhenUseForeachLoopIsCalledWithUnEqualDictionaries_ThenReturnsFalse()
    {
        Assert.False(DictionaryEqualityComparer.UseForeachLoop(_dict3, _dict4));
    }

    [Fact]
    public void WhenTheEqualityOperatorOrEqualsIsUsed_ThenEqualDictionariesAreNotEqual()
    {
        Assert.False(_dict1 == _dict2);
        Assert.False(_dict1.Equals(_dict2));
    }

    [Fact]
    public void WhenPairsAreAddedInADifferentOrder_ThenAllMethodsReturnTrue()
    {
        Assert.False(_dict1.SequenceEqual(_reversedOrder));
        Assert.True(DictionaryEqualityComparer.UseSequenceEqual(_dict1, _reversedOrder));
        Assert.True(DictionaryEqualityComparer.UseEnumerableAll(_dict1, _reversedOrder));
        Assert.True(DictionaryEqualityComparer.UseForeachLoop(_dict1, _reversedOrder));
    }

    [Fact]
    public void WhenAKeyIsMissingButTheCountsMatch_ThenAllMethodsReturnFalse()
    {
        Assert.False(DictionaryEqualityComparer.UseSequenceEqual(_dict1, _otherKey));
        Assert.False(DictionaryEqualityComparer.UseEnumerableAll(_dict1, _otherKey));
        Assert.False(DictionaryEqualityComparer.UseForeachLoop(_dict1, _otherKey));
    }

    [Fact]
    public void WhenOneDictionaryHoldsANullValue_ThenAllMethodsReturnFalseWithoutThrowing()
    {
        Assert.False(DictionaryEqualityComparer.UseForeachLoop(_withValue, _withNull));
        Assert.False(DictionaryEqualityComparer.UseForeachLoop(_withNull, _withValue));
        Assert.False(DictionaryEqualityComparer.UseEnumerableAll(_withValue, _withNull));
        Assert.False(DictionaryEqualityComparer.UseEnumerableAll(_withNull, _withValue));
        Assert.False(DictionaryEqualityComparer.UseSequenceEqual(_withValue, _withNull));
    }

    [Fact]
    public void WhenBothDictionariesHoldNullUnderTheSameKey_ThenAllMethodsReturnTrue()
    {
        Assert.True(DictionaryEqualityComparer.UseForeachLoop(_withNull, _withNullToo));
        Assert.True(DictionaryEqualityComparer.UseEnumerableAll(_withNull, _withNullToo));
        Assert.True(DictionaryEqualityComparer.UseSequenceEqual(_withNull, _withNullToo));
    }

    [Fact]
    public void WhenTheKeyComparersDiffer_ThenTheResultDependsOnTheArgumentOrder()
    {
        Dictionary<string, int> caseSensitive = new() { { "apple", 1 } };
        Dictionary<string, int> ignoreCase = new(StringComparer.OrdinalIgnoreCase) { { "APPLE", 1 } };

        Assert.True(DictionaryEqualityComparer.UseForeachLoop(caseSensitive, ignoreCase));
        Assert.False(DictionaryEqualityComparer.UseForeachLoop(ignoreCase, caseSensitive));
        Assert.False(DictionaryEqualityComparer.UseSequenceEqual(caseSensitive, ignoreCase));
    }

    [Fact]
    public void WhenOnlyTheSecondDictionaryIgnoresCase_ThenTheCheckInBothDirectionsCatchesAnExtraKey()
    {
        Dictionary<string, int> caseSensitive = new() { { "a", 1 }, { "A", 1 } };
        Dictionary<string, int> ignoreCase = new(StringComparer.OrdinalIgnoreCase) { { "a", 1 }, { "b", 1 } };

        Assert.True(DictionaryEqualityComparer.UseForeachLoop(caseSensitive, ignoreCase));
        Assert.False(DictionaryEqualityComparer.UseForeachLoop(ignoreCase, caseSensitive));
    }
}