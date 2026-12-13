namespace ConvertString2Int;

public static class CustomConvert
{
    public static int Parse(string strVal)
    {
        var num = 0;

        for (var i = 0; i < strVal.Length; i++)
        {
            num = num * 10 + (strVal[i] - '0');
        }

        return num;
    }
}
