namespace StaticClassExample;

public static class TestClass
{
    private static int number;

    static TestClass()
    {
        number = 54;
    }

    public static int GetNumber()
    {
        return number;
    }
}
