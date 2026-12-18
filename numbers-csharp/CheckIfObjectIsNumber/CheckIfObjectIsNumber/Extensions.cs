namespace CheckIfObjectIsNumber;

public static class Extensions
{
    public static bool IsNumber(this object value)
        => value is sbyte or byte or short or ushort or int or uint or long or ulong
            or Int128 or UInt128 or nint or nuint or Half or float or double or decimal;
}