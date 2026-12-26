using System.Globalization;
using System.Reflection;
using System.Resources;
using ReadStringFromResourceFile.Resources.Texts;

var rmEnglish 
    = new ResourceManager(@"ReadStringFromResourceFile.Resources.Texts.English", 
    Assembly.GetExecutingAssembly());
Console.WriteLine(rmEnglish.GetString("GREETINGS_TEXT"));

Console.WriteLine(English.GREETINGS_TEXT);

var french = CultureInfo.GetCultureInfo("fr-FR");
Console.WriteLine(rmEnglish.GetString("GREETINGS_TEXT", french));
Console.WriteLine(rmEnglish.GetString("LOGOFF", french));

English.Culture = french;
Console.WriteLine(English.GREETINGS_TEXT);
