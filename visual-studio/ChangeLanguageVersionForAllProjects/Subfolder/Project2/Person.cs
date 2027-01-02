// Uncomment the line below to see the actual language version
//#error version

namespace Project2;

// The field keyword needs C# 14, the version set in Subfolder/Directory.Build.props
public class Person
{
    public string Name
    {
        get;
        set => field = value.Trim();
    } = string.Empty;
}
