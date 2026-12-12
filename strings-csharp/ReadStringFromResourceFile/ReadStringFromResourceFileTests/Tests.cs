using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Globalization;
using System.Resources;

namespace Tests;

[TestClass]
public class Tests 
{
    const string HELLO_TEXT = "Hello, how are you?";
    const string FRENCH_HELLO_TEXT = "Bonjour, comment allez-vous ?";
    const string LOGOFF_TEXT = "Logout!";
    readonly ResourceManager _rmEnglish = new ResourceManager(@"ReadStringFromResourceFile.Resources.Texts.English", 
        typeof(ReadStringFromResourceFile.Resources.Texts.English).Assembly);

    [TestMethod]
    public void GivenEnglishResourceFileHandler_WhenUsingResourceManager_ThenResourceStringFetchedIsCorrect()
    {
        var greetingsText = _rmEnglish.GetString("GREETINGS_TEXT", CultureInfo.InvariantCulture);
        
        Assert.AreEqual(HELLO_TEXT, greetingsText);
    }

    [TestMethod]
    public void GivenResourceFile_WhenFetchingResourceDirectly_ThenResourceStringFetchedIsCorrect()
    {
        ReadStringFromResourceFile.Resources.Texts.English.Culture = CultureInfo.InvariantCulture;

        var greetingsText = ReadStringFromResourceFile.Resources.Texts.English.GREETINGS_TEXT;

        Assert.AreEqual(HELLO_TEXT, greetingsText);
    }

    [TestMethod]
    public void GivenFrenchCulture_WhenUsingResourceManager_ThenFrenchStringFetched()
    {
        var greetingsText = _rmEnglish.GetString("GREETINGS_TEXT", CultureInfo.GetCultureInfo("fr-FR"));

        Assert.AreEqual(FRENCH_HELLO_TEXT, greetingsText);
    }

    [TestMethod]
    public void GivenFrenchCulture_WhenKeyIsMissingInFrenchFile_ThenNeutralStringFetched()
    {
        var logoffText = _rmEnglish.GetString("LOGOFF", CultureInfo.GetCultureInfo("fr-FR"));

        Assert.AreEqual(LOGOFF_TEXT, logoffText);
    }

    [TestMethod]
    public void GivenCultureWithoutResourceFile_WhenUsingResourceManager_ThenNeutralStringFetched()
    {
        var greetingsText = _rmEnglish.GetString("GREETINGS_TEXT", CultureInfo.GetCultureInfo("de-DE"));

        Assert.AreEqual(HELLO_TEXT, greetingsText);
    }
}
