using HowToConvertJSONToDataTableInCSharp;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Data;

namespace Tests
{
    public class UntidyJsonTests
    {
        private const string MixedScores = """
            [{"FirstName":"Conrad","Score":90},
             {"FirstName":"Ana","Score":90.75}]
            """;

        [Fact]
        public void GivenEmptyArray_WhenUsingEitherLibrary_ThenTableIsEmpty()
        {
            Assert.Empty(ConvertMethods.UseNewtonsoftJson("[]")!.Rows);
            Assert.Empty(ConvertMethods.UseSystemTextJson("[]")!.Rows);
        }

        [Fact]
        public void GivenPropertyMissingFromFirstObject_WhenUsingEitherLibrary_ThenColumnIsAdded()
        {
            const string json = """[{"FirstName":"Conrad"},{"FirstName":"Ana","Subject":"Math"}]""";

            foreach (var table in new[] { ConvertMethods.UseNewtonsoftJson(json)!, ConvertMethods.UseSystemTextJson(json)! })
            {
                Assert.Equal(2, table.Columns.Count);
                Assert.Equal(DBNull.Value, table.Rows[0]["Subject"]);
                Assert.Equal("Math", table.Rows[1]["Subject"]);
            }
        }

        [Fact]
        public void GivenNullValue_WhenUsingEitherLibrary_ThenCellIsDBNull()
        {
            const string json = """[{"FirstName":"Conrad","Subject":null}]""";

            Assert.Equal(DBNull.Value, ConvertMethods.UseNewtonsoftJson(json)!.Rows[0]["Subject"]);
            Assert.Equal(DBNull.Value, ConvertMethods.UseSystemTextJson(json)!.Rows[0]["Subject"]);
        }

        [Fact]
        public void GivenIntegerInFirstRow_WhenUsingNewtonsoftJson_ThenLaterDecimalIsRounded()
        {
            var table = ConvertMethods.UseNewtonsoftJson(MixedScores)!;

            Assert.Equal(typeof(long), table.Columns["Score"]!.DataType);
            Assert.Equal(91L, table.Rows[1]["Score"]);
        }

        [Fact]
        public void GivenTableWithDefinedColumns_WhenUsingNewtonsoftJson_ThenDecimalIsKept()
        {
            var table = JsonConvert.DeserializeObject<ScoreTable>(MixedScores)!;

            Assert.Equal(typeof(decimal), table.Columns["Score"]!.DataType);
            Assert.Equal(90.75m, table.Rows[1]["Score"]);
        }

        [Fact]
        public void GivenIntegerInFirstRow_WhenUsingSystemTextJson_ThenEveryColumnIsString()
        {
            var table = ConvertMethods.UseSystemTextJson(MixedScores)!;

            Assert.Equal(typeof(string), table.Columns["Score"]!.DataType);
            Assert.Equal("90.75", table.Rows[1]["Score"]);
        }

        [Fact]
        public void GivenArrayInsideObject_WhenSelectingTheArray_ThenTableIsFilled()
        {
            const string json = """{"students":[{"FirstName":"Conrad"}]}""";

            Assert.Throws<JsonSerializationException>(() => ConvertMethods.UseNewtonsoftJson(json));

            var table = JObject.Parse(json)["students"]!.ToObject<DataTable>()!;
            Assert.Equal("Conrad", table.Rows[0]["FirstName"]);
        }

        [Theory]
        [InlineData("New York", "NewYork")]
        [InlineData("09:30", "9")]
        [InlineData("02134", "2134")]
        public void GivenOrdinaryText_WhenConvertingManually_ThenValueIsDamaged(string input, string stored)
        {
            var json = $$"""[{"Value":"{{input}}"}]""";

            Assert.Equal(stored, ConvertMethods.ManuallyConvertJsonToDataTable(json)!.Rows[0]["Value"]);
            Assert.Equal(input, ConvertMethods.UseNewtonsoftJson(json)!.Rows[0]["Value"]);
            Assert.Equal(input, ConvertMethods.UseSystemTextJson(json)!.Rows[0]["Value"]);
        }

        [Fact]
        public void GivenCommaInValue_WhenConvertingManually_ThenThrows()
        {
            const string json = """[{"City":"Boston, MA"}]""";

            Assert.Throws<IndexOutOfRangeException>(() => ConvertMethods.ManuallyConvertJsonToDataTable(json));
        }
    }
}