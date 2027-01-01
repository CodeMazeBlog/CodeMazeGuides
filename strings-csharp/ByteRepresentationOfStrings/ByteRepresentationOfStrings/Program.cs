using System.Text;
using ByteRepresentationOfStrings;

// Lets the console show characters outside its default code page
Console.OutputEncoding = Encoding.UTF8;

const string sampleString = "𝓒𝓸𝓭𝓮𝓜𝓪𝔃𝓮";
byte[] byteArray = StringByteConverter.GetBytes(sampleString);
string reconstructedString = StringByteConverter.GetString(byteArray);

Console.WriteLine(reconstructedString == sampleString);

byte[] spanBytes = StringByteConverter.GetBytesWithSpan(sampleString);
string spanString = StringByteConverter.GetStringWithSpan(spanBytes);

Console.WriteLine(spanString == sampleString);

byte[] fixedOrderBytes = StringByteConverter.GetLittleEndianBytes(sampleString);
string fixedOrderString = StringByteConverter.GetStringFromLittleEndianBytes(fixedOrderBytes);

Console.WriteLine(fixedOrderString == sampleString);

string cafe = "Café";
Console.WriteLine($"Raw:     {Convert.ToHexString(StringByteConverter.GetBytes(cafe))}");
Console.WriteLine($"Unicode: {Convert.ToHexString(Encoding.Unicode.GetBytes(cafe))}");
Console.WriteLine($"UTF-8:   {Convert.ToHexString(Encoding.UTF8.GetBytes(cafe))}");

string halfLetter = sampleString.Substring(0, 1);
Console.WriteLine($"Raw:     {Convert.ToHexString(StringByteConverter.GetBytes(halfLetter))}");
Console.WriteLine($"Unicode: {Convert.ToHexString(Encoding.Unicode.GetBytes(halfLetter))}");
Console.WriteLine($"UTF-8:   {Convert.ToHexString(Encoding.UTF8.GetBytes(halfLetter))}");

byte[] asciiBytes = Encoding.ASCII.GetBytes(cafe);
byte[] utf8Bytes = Encoding.UTF8.GetBytes(cafe);
Console.WriteLine("ASCII Output: " + Encoding.ASCII.GetString(asciiBytes));
Console.WriteLine("UTF-8 Output: " + Encoding.UTF8.GetString(utf8Bytes));
