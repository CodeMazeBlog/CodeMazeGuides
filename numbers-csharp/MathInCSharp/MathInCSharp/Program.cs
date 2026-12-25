// Abs
Math.Abs(-1); // returns 1

// Max
Math.Max(3.7, 1.8); // returns 3.7
Math.Max(5, Math.Max(9, 7)); // returns 9

// MaxMagnitude
Math.MaxMagnitude(-10.0, 3.0); //returns -10

// Min
Math.Min(5, 10); // returns 5

// MinMagnitude
Math.MinMagnitude(-10.0, 3.0); //returns 3

// BigMul
long result = Math.BigMul(int.MaxValue, int.MaxValue); // returns 4611686014132420609
long higherBits = Math.BigMul(long.MaxValue, long.MaxValue, out long lowerBits);
// higherBits is 4611686018427387903, lowerBits is 1
Int128 product = Math.BigMul(long.MaxValue, long.MaxValue);
// product is 85070591730234615847396907784232501249

// BitIncrement, BitDecrement
bool lhsIsSmaller = Math.BitDecrement(1.123) < 1.123; // returns true
bool rhsIsSmaller = Math.BitIncrement(1.123) > 1.123; // returns true

// Cbrt
Math.Cbrt(8.0); //returns 2

// CopySign
Math.CopySign(10.0, -2.0); // returns -10

// DivRem
var (quotient, rem) = Math.DivRem(15, 7); // (quotient, rem) is (2, 1)

// FusedMultiplyAdd
Math.FusedMultiplyAdd(1.0, 2.0, 3.0); // returns 1*2 + 3 = 5

// IEEERemainder
Math.IEEERemainder(3, 2); // returns -1
var val = 3 % 2; // val is 1

// ReciprocalEstimate, ReciprocalSqrtEstimate
Math.ReciprocalEstimate(2.0);// returns 0.5
Math.ReciprocalSqrtEstimate(4.0); // returns 1/(sqrt(4)) = 1/2 = 0.5

// Sign
Math.Sign(-5.0); // returns -1

// Sqrt
Math.Sqrt(4.0); // returns 2

// Exp
Math.Exp(1); // returns 2.71..

// ILogB
Math.ILogB(9.0); // returns 3
Math.ILogB(0.3); // returns -2

// Log
Math.Log(Math.Exp(4.0)); // returns 4
Math.Log(100, 10); // returns 2
Math.Log(1000, 10); // returns 2.9999999999999996

// Log10, Log2
Math.Log10(1000); // returns 3
Math.Log2(16); // returns 4

// Pow
Math.Pow(3.0, 3.0); // returns 3^3 = 27
long rounded = (long)Math.Pow(3, 35); // 50031545098999704
var exact = System.Numerics.BigInteger.Pow(3, 35); // 50031545098999707

// ScaleB
Math.ScaleB(3.0, 2); // returns 3.0*4 = 12

// Sin, Cos, Tan, SinCos
Math.Sin(Math.PI); // returns 1.2246467991473532E-16
Math.Cos(Math.PI); // returns -1
Math.Tan(Math.PI); // returns -1.2246467991473532E-16
Math.Sin(double.DegreesToRadians(30)); // returns 0.5
var (sin, cos) = Math.SinCos(0.0); // (sin, cos) is (0, 1)

// Asin, Acos, Atan, Atan2
Math.Asin(1); // returns Math.PI*0.5
Math.Acos(0); // returns Math.PI*0.5
Math.Acos(-1); // returns Math.PI
Math.Atan(double.PositiveInfinity); // returns 1.5707...
double angle = Math.Atan2(1, -1); // returns 2.356194490192345
double degrees = double.RadiansToDegrees(angle); // returns 135
double withAtan = double.RadiansToDegrees(Math.Atan(1.0 / -1)); // returns -45

// Sinh, Cosh, Tanh
Math.Sinh(0); // returns 0
Math.Cosh(0.0); // returns 1
Math.Tanh(0.0); //returns 0

// Asinh, Acosh, Atanh
Math.Asinh(0.0); // returns 0
Math.Acosh(1.0); // returns 0
Math.Atanh(0.0); // returns 0

// Ceiling
Math.Ceiling(3.001); // returns 4
Math.Ceiling(1.0); // returns 1

// Clamp
Math.Clamp(0.0, -1.0, 2.0); // returns 0
Math.Clamp(-10.0, -1.0, 2.0); // returns -1
Math.Clamp(10.0, -1.0, 2.0); // returns 2

// Floor
Math.Floor(1.0); // returns 1
Math.Floor(1.3); // returns 1
Math.Floor(1.999); // returns 1

// Round
Math.Round(1.49); // returns 1
Math.Round(1.49, 1); // returns 1.5
Math.Round(2.5); // returns 2
Math.Round(3.5); // returns 4
Math.Round(2.5, MidpointRounding.AwayFromZero); // returns 3

// Truncate
Math.Truncate(-2.2); // returns -2
Math.Truncate(2.2); // returns 2

// PI
Console.WriteLine(Math.PI); // prints 3.141592653589793

// E
Console.WriteLine(Math.E); // prints 2.718281828459045

// Tau
Console.WriteLine(Math.Tau); // prints 6.283185307179586

// Should We Use Math, MathF or the Numeric Types?
float side = MathF.Sqrt(2f); // 1.4142135
int larger = int.Max(3, 8); // 8
double hypotenuse = double.Hypot(3, 4); // 5
double quarter = double.Lerp(10, 20, 0.25); // 12.5
