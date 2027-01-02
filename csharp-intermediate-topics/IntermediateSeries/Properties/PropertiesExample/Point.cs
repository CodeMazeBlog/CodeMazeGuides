namespace PropertiesExample;

public class Point
{
    private int _x;

    public int X
    {
        get
        {
            return _x;
        }
        set
        {
            _x = CheckValue(value);
        }
    }

    private int CheckValue(int val)
    {
        if (val < 0)
        {
            return 0;
        }

        return val;
    }
}
