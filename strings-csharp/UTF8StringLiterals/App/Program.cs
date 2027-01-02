// See https://aka.ms/new-console-template for more information

using App;
using BenchmarkDotNet.Running;

Console.WriteLine(UTF8Examples.IsGetRequest("GET /articles HTTP/1.1"u8)); // True

Span<byte> buffer = stackalloc byte[64];
var written = UTF8Examples.EncodeToBuffer("José", buffer);

Console.WriteLine(written); // 5

var summary = BenchmarkRunner.Run<UTF8Benchmarks>();
