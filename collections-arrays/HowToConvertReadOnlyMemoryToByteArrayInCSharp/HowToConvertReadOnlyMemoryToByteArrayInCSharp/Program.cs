byte[] source = [1, 2, 3, 4, 5];
ReadOnlyMemory<byte> memory = source;

byte[] copy = memory.ToArray();
source[0] = 99;

Console.WriteLine(BitConverter.ToString(copy));
Console.WriteLine(ReferenceEquals(copy, source));
Console.WriteLine(BitConverter.ToString(memory[1..4].ToArray()));

byte[] buffer = [1, 2, 3, 4, 5];

Console.WriteLine(ReferenceEquals(MemoryConversions.GetArrayOrCopy(buffer), buffer));
Console.WriteLine(ReferenceEquals(MemoryConversions.GetArrayOrCopy(buffer.AsMemory(1, 3)), buffer));

var byteArray = MemoryConversions.ReadOnlyMemoryToByteArray<int>(new[] { 1, 2, 3 });
Console.WriteLine(BitConverter.ToString(byteArray));

byteArray = MemoryConversions.ReadOnlyMemoryToByteArray("foo".AsMemory());
Console.WriteLine(BitConverter.ToString(byteArray));

var path = Path.GetTempFileName();

byte[] hash = MemoryConversions.SaveText(path, "foo".AsMemory());
Console.WriteLine(BitConverter.ToString(hash));

hash = MemoryConversions.SaveTextWithoutCopy(path, "foo".AsMemory());
Console.WriteLine(BitConverter.ToString(hash));

File.Delete(path);
