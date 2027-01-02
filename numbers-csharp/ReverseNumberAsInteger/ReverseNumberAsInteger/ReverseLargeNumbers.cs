using System.Numerics;

namespace ReverseNumberAsInteger
{
    public static class ReverseLargeNumbers
    {
        public static BigInteger ReverseUsingDigitExtractionAndReconstruction(BigInteger num)
        {
            BigInteger reversedNumber = 0;

            while (num != 0)
            {
                var remainder = num % 10;
                reversedNumber = reversedNumber * 10 + remainder;
                num /= 10;
            }

            return reversedNumber;
        }        

        public static BigInteger ReverseUsingPowersOf10(BigInteger num)
        {
            var isNegative = num < 0;
            num = BigInteger.Abs(num);

            BigInteger reversedNumber = 0;
            var powerOf10 = GetHighestPowerOf10(num);

            while (num != 0)
            {
                reversedNumber += num % 10 * powerOf10;
                num /= 10;
                powerOf10 /= 10;
            }

            return isNegative ? -reversedNumber : reversedNumber;
        }

        public static BigInteger ReverseBySwappingDigits(BigInteger num)
        {
            var isNegative = num < 0;
            num = BigInteger.Abs(num);

            BigInteger reversedNumber = 0;
            var leftPow = GetHighestPowerOf10(num);
            BigInteger rightPow = 1;

            while (leftPow >= rightPow)
            {
                var leftDigit = (num / leftPow) % 10;
                var rightDigit = (num / rightPow) % 10;

                if (leftPow != rightPow)
                {
                    reversedNumber += leftDigit * rightPow;
                    reversedNumber += rightDigit * leftPow;
                }
                else
                {
                    reversedNumber += leftDigit * leftPow;
                }

                leftPow /= 10;
                rightPow *= 10;
            }

            return isNegative ? -reversedNumber : reversedNumber;
        }

        public static BigInteger ReverseUsingRecursion(BigInteger num, BigInteger reversedNumber = new BigInteger())
        {
            if (num == 0)
            {
                return reversedNumber;
            }

            var remainder = num % 10;
            reversedNumber = reversedNumber * 10 + remainder;

            return ReverseUsingRecursion(num / 10, reversedNumber);
        }
        
        public static BigInteger ReverseAsString(BigInteger num)
        {
            var isNegative = false;

            if (num < 0)
            {
                isNegative = true;
                num *= -1;
            }

            string numStr = num.ToString();
            char[] charArray = numStr.ToCharArray();
            Array.Reverse(charArray);

            string reversedStr = new(charArray);

            return isNegative ? -BigInteger.Parse(reversedStr) : BigInteger.Parse(reversedStr);
        }

        private static BigInteger GetHighestPowerOf10(BigInteger num)
        {
            BigInteger powerOf10 = 1;

            while (powerOf10 * 10 <= num)
            {
                powerOf10 *= 10;
            }

            return powerOf10;
        }
    }
}