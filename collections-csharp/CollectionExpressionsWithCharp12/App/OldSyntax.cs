namespace App;

public static class OldSyntax
{
    public static int[][] CreateArraysUsingOldSyntax()
    {
        int[] oldSyntax1 = new int[] { 1, 2, 3, 4 };
        int[] oldSyntax2 = new [] { 1, 2, 3, 4 };
        int[] oldSyntax3 =  { 1, 2, 3, 4 };

        return [oldSyntax1, oldSyntax2, oldSyntax3];
    }

    public static List<string> CreateListUsingOldSyntax()
    {
        List<string> flaggedList = new List<string> { "John", "Paul" };

        return flaggedList;
    }

    public static List<string> CreateListUsingSimplifiedSyntax()
    {
        List<string> simplifiedList = ["John", "Paul"];

        return simplifiedList;
    }
}
