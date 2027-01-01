using System.Security.Cryptography;
using EncryptingAndDecryptingStringInCSharp;

namespace Tests;

public class StringEncryptionTests
{
    private const string Passphrase = "example-passphrase-only";
    private const string ClearText = "We use encryption to obscure a piece of information.";

    private readonly StringEncryptionService _encryptionService = new();

    [Theory]
    [InlineData(ClearText)]
    [InlineData("")]
    [InlineData("\u010Ca\u010Dak, \u6771\u4EAC, \U0001F510")]
    public void WhenDecryptingAnEncryptedText_ThenOriginalTextIsObtained(string clearText)
    {
        var encrypted = _encryptionService.Encrypt(clearText, Passphrase);
        var decrypted = _encryptionService.Decrypt(encrypted, Passphrase);

        Assert.Equal(clearText, decrypted);
    }

    [Fact]
    public void WhenDecryptingAnEncryptedTextWithInvalidPassPhrase_ThenDecryptionFails()
    {
        var encrypted = _encryptionService.Encrypt(ClearText, Passphrase);

        Assert.Throws<AuthenticationTagMismatchException>(
            () => _encryptionService.Decrypt(encrypted, "wrong-passphrase"));
    }

    [Fact]
    public void WhenEncryptedTextIsChanged_ThenDecryptionFails()
    {
        var data = Convert.FromBase64String(_encryptionService.Encrypt(ClearText, Passphrase));
        data[^1] ^= 1;
        var changed = Convert.ToBase64String(data);

        Assert.Throws<AuthenticationTagMismatchException>(
            () => _encryptionService.Decrypt(changed, Passphrase));
    }

    [Fact]
    public void WhenEncryptingTheSameTextTwice_ThenResultsAreDifferent()
    {
        var first = _encryptionService.Encrypt(ClearText, Passphrase);
        var second = _encryptionService.Encrypt(ClearText, Passphrase);

        Assert.NotEqual(first, second);
    }
}
