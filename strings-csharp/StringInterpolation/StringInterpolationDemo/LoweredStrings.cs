using System.Runtime.CompilerServices;

namespace StringInterpolationDemo
{
    public static class LoweredStrings
    {
        public static string ThisManyBottlesOfBeerOnTheWall(int bottles)
        {
            var handler = new DefaultInterpolatedStringHandler(47, 2);
            handler.AppendFormatted(bottles);
            handler.AppendLiteral(" bottles of beer on the wall, ");
            handler.AppendFormatted(bottles);
            handler.AppendLiteral(" bottles of beer.");

            return handler.ToStringAndClear();
        }
    }
}
