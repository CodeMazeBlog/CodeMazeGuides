using String = System.Int32;

namespace StringVsString;

public static class ContextMatters
{
    public static (Type Foo, Type Bar) GetTypes()
    {
        string foo = "20";
        String bar = 20;

        return (foo.GetType(), bar.GetType());
    }
}
