using System.Buffers;
using BenchmarkDotNet.Running;
using FileToByteArray;

var filePath = Path.GetTempFileName();
File.WriteAllBytes(filePath, [1, 2, 3, 4, 5]);

var bytes = File.ReadAllBytes(filePath);
Console.WriteLine(bytes.Length);

var sameBytes = await File.ReadAllBytesAsync(filePath);

var (rentedArray, length) = ToByteArrayMethods.ConvertToPooledArray(filePath);
try
{
    ReadOnlySpan<byte> fileBytes = rentedArray.AsSpan(0, length);
    Console.WriteLine($"{fileBytes.Length} file bytes in a {rentedArray.Length}-byte array");
}
finally
{
    ArrayPool<byte>.Shared.Return(rentedArray);
}

File.Delete(filePath);

BenchmarkSwitcher.FromAssembly(typeof(Program).Assembly).Run(args);