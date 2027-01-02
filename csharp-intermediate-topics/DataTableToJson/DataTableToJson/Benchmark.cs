using BenchmarkDotNet.Attributes;
using Bogus;
using DataTableToJsonTest;
using System.Data;

namespace DataTableToJsonTests
{
    [InProcess]
    [GroupBenchmarksBy(BenchmarkDotNet.Configs.BenchmarkLogicalGroupRule.ByParams)]
    [MemoryDiagnoser]
    [Orderer(BenchmarkDotNet.Order.SummaryOrderPolicy.FastestToSlowest)]
    [RankColumn, MeanColumn, MedianColumn]
    [HideColumns("Gen0", "Gen1", "Gen2")]
    public class Benchmark
    {
        private readonly Faker<Student> _faker = new Faker<Student>().UseSeed(2026);

        private DataTable dataTable = new();

        [Params(1_000, 10_000, 100_000)]
        public int RowCount { get; set; }

        [GlobalSetup]
        public void Setup() => dataTable = GenerateDummyDataTable(RowCount);

        public DataTable GenerateDummyDataTable(int count = 1000)
        {
            var dt = new DataTable();
            dt.Columns.Add("FirstName", typeof(string));
            dt.Columns.Add("LastName", typeof(string));
            dt.Columns.Add("BirthYear", typeof(int));

            foreach (var item in _faker
                .RuleFor(m => m.FirstName, faker => faker.Person.FirstName)
                .RuleFor(m => m.LastName, faker => faker.Person.LastName)
                .RuleFor(m => m.BirthYear, faker => faker.Person.DateOfBirth.Year)
                .Generate(count))
                dt.Rows.Add(new object[] { item.FirstName, item.LastName, item.BirthYear });

            return dt;
        }

        [Benchmark]
        public string NewtonsoftJsonNet() => Methods.DataTableNewtonsoftJsonNet(dataTable);

        [Benchmark]
        public string SystemTextJson() => Methods.DataTableSystemTextJson(dataTable);

        [Benchmark]
        public string Linq() => Methods.DataTableLinq(dataTable);

        [Benchmark]
        public string StringBuilder() => Methods.DataTableStringBuilder(dataTable);
    }
}
