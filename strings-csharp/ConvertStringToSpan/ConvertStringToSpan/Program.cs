using BenchmarkDotNet.Running;
using ConvertStringToSpan;

class Program
{
    static void Main(string[] args)
    {
        var stringExample = new StringExample();

        var span1 = stringExample.ConvertStringToSpanUsingToCharArray();
        Console.WriteLine(span1.ToString());

        var span2 = stringExample.ConvertStringToSpanUsingUnsafe();
        Console.WriteLine(span2.ToString());

        var span3 = stringExample.ConvertStringToSpanUsingAsSpan();
        Console.WriteLine(span3.ToString());

        var span4 = stringExample.ConvertStringToReadOnlySpanUsingAsSpan();
        Console.WriteLine(span4.ToString());

        var span5 = stringExample.ConvertStringToSpan();
        Console.WriteLine(span5.ToString());

        var world = stringExample.SliceStringUsingAsSpan();
        Console.WriteLine(world.ToString());

        var commas = "a,b,c".CountCommas();
        Console.WriteLine(commas);

        // Don't do this: writing through the unsafe span changes the interned literal
        var unsafeSpan = stringExample.ConvertStringToSpanUsingUnsafe();
        unsafeSpan[0] = 'J';
        Console.WriteLine("Hello, World!");

        var summary = BenchmarkRunner.Run<StringExample>();
    }
}
