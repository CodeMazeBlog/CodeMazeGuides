using System.Text.Json;
using ExcludePropertyJsonInCSharp;
using ExcludePropertyJsonInCSharp.Models;
using ExcludePropertyJsonInCSharp.Serializers;

namespace Tests
{
    [TestClass]
    public class AdditionalExcludePropertyJsonTests
    {
        private static string Lines(params string[] lines) => string.Join(Environment.NewLine, lines);

        [TestMethod]
        public void WhenExcludeUsingModifier_ThenReturnNotIgnoredPropertiesNames()
        {
            var json = MicrosoftSerializer.ExcludeUsingModifier(Program.Movie);

            var expectedResult = Lines("{", "  \"Name\": \"Titanic\",", "  \"Description\": \"It is based on accounts of the sinking of the RMS Titanic\"", "}");

            Assert.AreEqual(expectedResult, json);
        }

        [TestMethod]
        public void WhenConditionalIgnore_ThenNeverOverridesGlobalNullSetting()
        {
            var json = MicrosoftSerializer.ConditionalIgnore(Program.Product);

            var expectedResult = Lines("{", "  \"Id\": 1,", "  \"Category\": null", "}");

            Assert.AreEqual(expectedResult, json);
        }

        [TestMethod]
        public void WhenConditionalIgnoreWithNewtonsoft_ThenIncludeOverridesGlobalNullSetting()
        {
            var json = NewtonsoftSerializer.ConditionalIgnore(Program.ProductNewtonsoft);

            var expectedResult = Lines("{", "  \"Id\": 1,", "  \"Category\": null", "}");

            Assert.AreEqual(expectedResult, json);
        }

        [TestMethod]
        public void WhenSystemTextJsonSerializesDataContract_ThenDataMemberIsNotHonoured()
        {
            var json = JsonSerializer.Serialize(Program.Customer);

            Assert.AreEqual("{\"Id\":1,\"Name\":\"John\",\"LastName\":\"Smith\"}", json);
        }

        [TestMethod]
        public void WhenNewtonsoftSerializesStjJsonIgnore_ThenPropertyIsWritten()
        {
            var json = Newtonsoft.Json.JsonConvert.SerializeObject(Program.Person);

            Assert.AreEqual("{\"Id\":1,\"Name\":\"John\",\"LastName\":\"Smith\"}", json);
        }

        [TestMethod]
        public void WhenDeserializingIgnoredProperty_ThenValueIsNotRead()
        {
            var person = JsonSerializer.Deserialize<Person>("{\"Id\":5,\"Name\":\"John\"}");

            Assert.AreEqual(0, person!.Id);
            Assert.AreEqual("John", person.Name);
        }
    }
}
