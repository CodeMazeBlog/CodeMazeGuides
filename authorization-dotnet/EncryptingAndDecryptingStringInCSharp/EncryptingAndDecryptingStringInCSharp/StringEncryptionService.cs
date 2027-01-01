using System.Security.Cryptography;
using System.Text;

namespace EncryptingAndDecryptingStringInCSharp;

public class StringEncryptionService
{
    private const int SaltSize = 16; // 16 bytes equal 128 bits.
    private const int NonceSize = 12;
    private const int TagSize = 16;
    private const int KeySize = 32; // 32 bytes equal 256 bits.
    private const int Iterations = 600_000;

    private static byte[] DeriveKeyFromPassword(string password, byte[] salt)
    {
        return Rfc2898DeriveBytes.Pbkdf2(password,
                                         salt,
                                         Iterations,
                                         HashAlgorithmName.SHA256,
                                         KeySize);
    }

    public string Encrypt(string clearText, string passphrase)
    {
        var salt = RandomNumberGenerator.GetBytes(SaltSize);
        var nonce = RandomNumberGenerator.GetBytes(NonceSize);
        var key = DeriveKeyFromPassword(passphrase, salt);

        var clearBytes = Encoding.UTF8.GetBytes(clearText);
        var cipherBytes = new byte[clearBytes.Length];
        var tag = new byte[TagSize];

        using var aes = new AesGcm(key, TagSize);
        aes.Encrypt(nonce, clearBytes, cipherBytes, tag);

        byte[] result = [.. salt, .. nonce, .. tag, .. cipherBytes];

        return Convert.ToBase64String(result);
    }

    public string Decrypt(string encryptedText, string passphrase)
    {
        var data = Convert.FromBase64String(encryptedText);

        var tagStart = SaltSize + NonceSize;
        var cipherStart = tagStart + TagSize;

        var salt = data[..SaltSize];
        var nonce = data[SaltSize..tagStart];
        var tag = data[tagStart..cipherStart];
        var cipherBytes = data[cipherStart..];

        var key = DeriveKeyFromPassword(passphrase, salt);
        var clearBytes = new byte[cipherBytes.Length];

        using var aes = new AesGcm(key, TagSize);
        aes.Decrypt(nonce, cipherBytes, tag, clearBytes);

        return Encoding.UTF8.GetString(clearBytes);
    }
}
