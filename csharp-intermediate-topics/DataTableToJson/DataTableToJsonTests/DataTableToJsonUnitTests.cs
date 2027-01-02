using DataTableToJsonTest;
using DataTableToJsonTests;
using System.Data;
using System.Text.Json;

namespace DataTableToJsonTestsTests
{
    [TestClass]
    public class DataTableToJsonTestsUnitTests
    {
        private static readonly DataTable dataTable = new Benchmark().GenerateDummyDataTable();

        private static readonly Func<DataTable, string>[] allMethods =
        [
            Methods.DataTableNewtonsoftJsonNet,
            Methods.DataTableSystemTextJson,
            Methods.DataTableStringBuilder,
            Methods.DataTableLinq
        ];

        [TestMethod]
        public void GivenDataTable_WhenUsingNewtonsoftJsonNet_VerifyResult()
        {
            var json = Methods.DataTableNewtonsoftJsonNet(dataTable);
            Assert.IsTrue(ValidateJson(json));
        }

        [TestMethod]
        public void GivenDataTable_WhenUsingSystemTextJson_VerifyResult()
        {
            var json = Methods.DataTableSystemTextJson(dataTable);
            Assert.IsTrue(ValidateJson(json));
        }

        [TestMethod]
        public void GivenDataTable_WhenUsingStringBuilder_VerifyResult()
        {
            var json = Methods.DataTableStringBuilder(dataTable);
            Assert.IsTrue(ValidateJson(json));
        }

        [TestMethod]
        public void GivenDataTable_WhenUsingLINQ_VerifyResult()
        {
            var json = Methods.DataTableLinq(dataTable);
            Assert.IsTrue(ValidateJson(json));
        }

        [TestMethod]
        public void GivenSpecialCharacters_WhenUsingAnyMethod_ThenTextSurvivesTheRoundTrip()
        {
            const string text = "Sam \"Ace\"\nC:\\Students";

            foreach (var method in allMethods)
            {
                using var document = JsonDocument.Parse(method(CreateTable("Nick \"name\"", typeof(string), text)));
                var value = document.RootElement[0].GetProperty("Nick \"name\"").GetString();

                Assert.AreEqual(text, value);
            }
        }

        [TestMethod]
        public void GivenIntColumn_WhenUsingAnyMethod_ThenValueIsJsonNumber()
        {
            foreach (var method in allMethods)
            {
                Assert.AreEqual("[{\"Value\":1998}]", method(CreateTable("Value", typeof(int), 1998)));
            }
        }

        [TestMethod]
        public void GivenDBNull_WhenUsingAnyMethod_ThenValueIsJsonNull()
        {
            foreach (var method in allMethods)
            {
                Assert.AreEqual("[{\"Value\":null}]", method(CreateTable("Value", typeof(int), DBNull.Value)));
            }
        }

        [TestMethod]
        public void GivenEmptyTable_WhenUsingAnyMethod_ThenResultIsEmptyArray()
        {
            var table = new DataTable();
            table.Columns.Add("Value", typeof(int));

            foreach (var method in allMethods)
            {
                Assert.AreEqual("[]", method(table));
            }
        }

        [TestMethod]
        public void GivenDataTable_WhenSerializedDirectlyWithSystemTextJson_ThenThrows()
        {
            var table = CreateTable("Value", typeof(int), 1998);

            Assert.ThrowsExactly<NotSupportedException>(() => JsonSerializer.Serialize(table));
        }

        private static DataTable CreateTable(string columnName, Type type, object value)
        {
            var table = new DataTable();
            table.Columns.Add(columnName, type);
            table.Rows.Add(value);

            return table;
        }

        private static bool ValidateJson(string json)
        {
            var dt = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(json);
            return dt?.Rows.Count == dataTable.Rows.Count;
        }
    }
}