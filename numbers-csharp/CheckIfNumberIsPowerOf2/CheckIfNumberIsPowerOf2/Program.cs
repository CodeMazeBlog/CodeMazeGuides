using System.Numerics;
using CheckIfNumberIsPowerOf2;

Console.WriteLine(PowerOf2Verifier.CheckWithLog(4611686018427387905)); // True

Console.WriteLine(BitOperations.IsPow2(1024));                // True
Console.WriteLine(BitOperations.IsPow2(1000));                // False
Console.WriteLine(BitOperations.IsPow2(4611686018427387905)); // False

int number = 1000;

Console.WriteLine(BitOperations.RoundUpToPowerOf2((uint)number)); // 1024
Console.WriteLine(BitOperations.Log2((uint)number));              // 9

int exponent = 10;

Console.WriteLine(1 << exponent);   // 1024
Console.WriteLine(1L << 40);        // 1099511627776
Console.WriteLine(Math.Pow(2, 10)); // 1024
