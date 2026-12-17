using DeserializeComplexJSONObject;
using DeserializeComplexJSONObject.POCO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Text.Json;

namespace Tests
{
    [TestClass]
    public class Tests
    {
        private readonly MicrosoftDeserializer _microsoftDeserializer;
        private readonly NewtonsoftDeserializer _newtonsoftDeserializer;

        private readonly string _json;

        public Tests()
        {
            _microsoftDeserializer = new();
            _newtonsoftDeserializer = new();

            _json = JsonComplexObject.Json;
        }

        [TestMethod]
        public void WhenRunTheMainMethod_ThenWriteResultsAtTheConsole()
        {
            Program.Main(Array.Empty<string>());

            Assert.AreEqual(1, Program.OutputResult);
        }

        [TestMethod]
        public void GivenAJsonString_WhenUsingGenericSystemTextJson_ThenReturnACompanyInstance()
        {
            var company = _microsoftDeserializer.DeserializeUsingGenericSystemTextJson(_json);

            Assert.IsNotNull(company);
        }

        [TestMethod]
        public void GivenAJsonString_WhenUsingSystemTextJson_ThenReturnACompanyInstance()
        {
            var company = _microsoftDeserializer.DeserializeUsingSystemTextJson(_json);

            Assert.IsNotNull(company);
        }

        [TestMethod]
        public void GivenAJsonString_WhenUsingNewtonsoftJson_ThenReturnACompanyInstance()
        {
            var company = _newtonsoftDeserializer.DeserializeUsingGenericNewtonsoftJson(_json);

            Assert.IsNotNull(company);
        }

        [TestMethod]
        public void GivenAJsonString_WhenUsingSystemTextJson_ThenNestedObjectsAndArraysAreFilled()
        {
            var company = _microsoftDeserializer.DeserializeUsingGenericSystemTextJson(_json);

            Assert.IsNotNull(company?.Employees);
            Assert.HasCount(3, company.Employees);
            Assert.AreEqual("Engineer Manager", company.Employees[0].Position?.Description);
            Assert.HasCount(2, company.Employees[0].Benefits!);
        }

        [TestMethod]
        public void GivenAJsonString_WhenUsingNewtonsoftJson_ThenNestedObjectsAndArraysAreFilled()
        {
            var company = _newtonsoftDeserializer.DeserializeUsingGenericNewtonsoftJson(_json);

            Assert.IsNotNull(company?.Employees);
            Assert.HasCount(3, company.Employees);
            Assert.AreEqual("Engineer Manager", company.Employees[0].Position?.Description);
            Assert.HasCount(2, company.Employees[0].Benefits!);
        }

        [TestMethod]
        public void GivenCamelCaseJson_WhenSystemTextJsonUsesDefaultOptions_ThenPropertiesKeepTheirDefaults()
        {
            var company = JsonSerializer.Deserialize<Company>(_json);

            Assert.IsNotNull(company);
            Assert.IsNull(company.Name);
            Assert.IsNull(company.Employees);
        }

        [TestMethod]
        public void GivenANumberWrittenAsAString_WhenSystemTextJsonUsesDefaultNumberHandling_ThenThrowJsonException()
        {
            const string json = """{ "employees": [ { "fullName": "John Doe", "anualSalary": "100000" } ] }""";

            var exception = Assert.ThrowsExactly<JsonException>(() =>
                JsonSerializer.Deserialize<Company>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }));

            StringAssert.Contains(exception.Message, "$.employees[0].anualSalary");
        }
    }
}