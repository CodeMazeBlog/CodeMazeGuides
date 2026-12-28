using System.Security.Cryptography;
using System.Text;
using EncryptingAndDecryptingStringInCSharp;

var encryptionService = new StringEncryptionService();
const string passphrase = "example-passphrase-only";

var encrypted = encryptionService.Encrypt("We use encryption to obscure a piece of information.",
                                          passphrase);

Console.WriteLine($"Encrypted data: {encrypted}");

var decrypted = encryptionService.Decrypt(encrypted, passphrase);

Console.WriteLine($"Decrypted data: {decrypted}");

try
{
    encryptionService.Decrypt(encrypted, "wrong-passphrase");
}
catch (AuthenticationTagMismatchException ex)
{
    Console.WriteLine(ex.Message);
}

// Don't copy this: a fixed IV and no integrity check.
var clearBytes = Encoding.UTF8.GetBytes("We use encryption to obscure a piece of information.");
var fixedIv = new byte[16];

using var aes = Aes.Create();
var first = aes.EncryptCbc(clearBytes, fixedIv);
var second = aes.EncryptCbc(clearBytes, fixedIv);

Console.WriteLine($"Same encrypted bytes twice: {first.SequenceEqual(second)}");

first[0] ^= 1; // Someone changes the stored data.
var changed = aes.DecryptCbc(first, fixedIv);

Console.WriteLine($"Decrypted without an error: {changed.Length} bytes");
Console.WriteLine($"Still the original text: {changed.SequenceEqual(clearBytes)}");
