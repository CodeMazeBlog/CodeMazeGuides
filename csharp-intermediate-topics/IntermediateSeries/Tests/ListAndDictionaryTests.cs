using ListExamples;

namespace Tests;

public class ListAndDictionaryTests
{
    [Fact]
    public void WhenListExamplesRuns_ThenItPrintsTheResultOfEveryMethod()
    {
        var lines = ConsoleRunner.Run("ListExamples");

        Assert.Equal(
            ["0", "0", "0", "5", "2",
             "34", "58", "69", "",
             "34", "58", "69", "1", "22", "44", "",
             "The number 34 exists in a list", "The number 58 is on the index: 1", "",
             "34", "58", "69", "1", "22", "44", "",
             "5", "0"], lines);
    }

    [Fact]
    public void WhenDictionaryExamplesRuns_ThenItPrintsTheResultOfEveryMethod()
    {
        var lines = ConsoleRunner.Run("DictionaryExamples");

        // A dictionary doesn't promise an order, so the lines of one loop are sorted before the comparison.
        Assert.Equal(23, lines.Length);
        Assert.Equal(["0", "0", "1", "100"], lines[0..4]);
        Assert.Equal(["Key: First, value: 100", "Key: Second, value: 200", "Key: Third, value: 300"], Sorted(lines[4..7]));
        Assert.Equal(["Key: First, value: 100", "Key: Third, value: 300"], Sorted(lines[8..10]));
        Assert.Equal(["", "It contains key", "It contains value", "", "There is no key Second", "", "2"], lines[10..17]);
        Assert.Equal(["First", "Third"], Sorted(lines[17..19]));
        Assert.Equal(["100", "300"], Sorted(lines[19..21]));
        Assert.Equal(["", "0"], lines[21..23]);
    }

    [Fact]
    public void WhenListIsCreatedWithCapacity_ThenItHasNoElements()
    {
        List<int> numbers = new List<int>(2);

        Assert.Empty(numbers);
        Assert.Equal(2, numbers.Capacity);
        Assert.Throws<ArgumentOutOfRangeException>(() => numbers[0]);
    }

    [Fact]
    public void WhenListIsFullToItsCapacity_ThenItStillGrows()
    {
        List<int> numbers = new List<int>(2);

        numbers.Add(34);
        numbers.Add(58);
        numbers.Add(69);

        Assert.Equal([34, 58, 69], numbers);
    }

    [Fact]
    public void WhenListHoldsStudents_ThenWeReachAStudentByIndex()
    {
        List<Student> students = new List<Student>();
        students.Add(new Student("John", "Doe"));

        Assert.Equal("John Doe", students[0].GetFullName());
    }

    [Fact]
    public void WhenListIsCreatedFromAnArray_ThenItIsACopy()
    {
        int[] nums = [1, 2, 3, 4, 5];
        List<int> numbers = new List<int>(nums);

        numbers[0] = 100;

        Assert.Equal(1, nums[0]);
    }

    [Fact]
    public void WhenElementExistsTwice_ThenIndexOfAndLastIndexOfReturnTheFirstAndTheLastPosition()
    {
        List<int> numbers = [34, 58, 69, 58];

        Assert.Equal(1, numbers.IndexOf(58));
        Assert.Equal(3, numbers.LastIndexOf(58));
        Assert.Equal(-1, numbers.IndexOf(7));
        Assert.Equal(-1, numbers.LastIndexOf(7));
    }

    [Fact]
    public void WhenRemoveIsCalled_ThenOnlyTheFirstOccurrenceGoesAndTheResultSaysIfItWasFound()
    {
        List<int> numbers = [69, 34, 69];

        Assert.True(numbers.Remove(69));
        Assert.Equal([34, 69], numbers);
        Assert.False(numbers.Remove(7));
    }

    [Fact]
    public void WhenArrayIsTooSmall_ThenCopyToThrows()
    {
        List<int> numbers = [34, 58, 69];

        Assert.Throws<ArgumentException>(() => numbers.CopyTo(new int[2]));
    }

    [Fact]
    public void WhenArrayIsLarger_ThenCopyToStartsFromItsBeginning()
    {
        List<int> numbers = [34, 58, 69];
        int[] copyArray = new int[5];

        numbers.CopyTo(copyArray);

        Assert.Equal([34, 58, 69, 0, 0], copyArray);
    }

    [Fact]
    public void WhenKeyDoesNotExistInDictionary_ThenReadingThrowsAndTryGetValueReturnsFalse()
    {
        Dictionary<string, int> dictExample = new Dictionary<string, int>();

        Assert.Throws<KeyNotFoundException>(() => dictExample["First"]);
        Assert.False(dictExample.TryGetValue("First", out int number));
        Assert.Equal(0, number);
        Assert.False(dictExample.Remove("First"));
    }

    [Fact]
    public void WhenKeyAlreadyExistsInDictionary_ThenAddThrowsAndTheSquareBracketsReplaceTheValue()
    {
        Dictionary<string, int> dictExample = new Dictionary<string, int>();
        dictExample.Add("First", 100);

        Assert.Throws<ArgumentException>(() => dictExample.Add("First", 5));
        Assert.Equal(100, dictExample["First"]);

        dictExample["First"] = 5;
        Assert.Equal(5, dictExample["First"]);
        Assert.Single(dictExample);

        dictExample["Second"] = 200;
        Assert.Equal(2, dictExample.Count);
    }

    [Fact]
    public void WhenDictionaryIsCreatedFromAnotherOne_ThenItIsACopy()
    {
        Dictionary<string, int> dictExample1 = new Dictionary<string, int>(5);
        dictExample1.Add("First", 100);

        Dictionary<string, int> dictExample2 = new Dictionary<string, int>(dictExample1);
        dictExample2.Add("Second", 200);

        Assert.Equal(2, dictExample2.Count);
        Assert.Single(dictExample1);
    }

    private static string[] Sorted(string[] lines)
    {
        return lines.Order(StringComparer.Ordinal).ToArray();
    }
}
