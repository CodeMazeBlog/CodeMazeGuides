using CsvHelper;
using Microsoft.VisualBasic.FileIO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using ReadFromCsv;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace ReadFromCsvTests;

[TestClass]
public class ReadFromCsvTests
{
    private static readonly DateTime FifthOfMarch2006 = new(2006, 3, 5);

    [TestMethod]
    public void GivenTheSampleFile_WhenReadingPersons_ThenEveryRowIsMapped()
    {
        var persons = ReadMethods.ReadPersons();

        Assert.AreEqual(3, persons.Count);
        Assert.AreEqual("Steve", persons[1].Name);
        Assert.IsFalse(persons[1].IsLiving);
        Assert.AreEqual(FifthOfMarch2006, persons[2].DateOfBirth);
    }

    [TestMethod]
    public void GivenHeaderlessCsvFile_WhenReadingPersons_ThenEveryFieldIsMapped()
    {
        var csvFile = "1,John,True,03/05/2006\n"
            + "2,Steve,False,03/05/2006\n"
            + "3,James,True,03/05/2006";

        using var csv = CsvReader.FromText(csvFile, new CsvReaderOptions { HasHeader = false });

        var persons = csv.GetRecords<Person>().ToList();

        Assert.AreEqual(3, persons.Count);
        Assert.AreEqual(1, persons[0].Id);
        Assert.AreEqual("John", persons[0].Name);
        Assert.IsTrue(persons[0].IsLiving);
        Assert.AreEqual(FifthOfMarch2006, persons[0].DateOfBirth);
    }

    [TestMethod]
    public void GivenHeaderlessCsvFile_WhenHasHeaderIsLeftOn_ThenTheFirstRowIsLost()
    {
        var csvFile = "1,John,True,03/05/2006\n2,Steve,False,03/05/2006";

        using var csv = CsvReader.FromText(csvFile);

        var persons = csv.GetRecords<Person>().ToList();

        Assert.AreEqual(1, persons.Count);
        Assert.AreEqual(2, persons[0].Id);
    }

    [TestMethod]
    public void GivenAClassWeCannotAnnotate_WhenItHasARecordMap_ThenTheMapSuppliesTheColumns()
    {
        var csvFile = "1,John,True,03/05/2006\n2,Steve,False,03/05/2006";

        using var csv = CsvReader.FromText(csvFile, new CsvReaderOptions { HasHeader = false });

        var persons = csv.GetRecords<ReadFromCsv.Mapped.Person>().ToList();

        Assert.AreEqual(2, persons.Count);
        Assert.AreEqual("Steve", persons[1].Name);
        Assert.AreEqual(FifthOfMarch2006, persons[1].DateOfBirth);
    }

    [TestMethod]
    public void GivenADate_WhenTheFormatProviderChanges_ThenTheDayAndMonthSwap()
    {
        var csvFile = "1,John,True,03/05/2006";

        using (var invariant = CsvReader.FromText(csvFile, new CsvReaderOptions { HasHeader = false }))
        {
            Assert.AreEqual(FifthOfMarch2006, invariant.GetRecords<Person>().Single().DateOfBirth);
        }

        var british = new CsvReaderOptions
        {
            HasHeader = false,
            FormatProvider = new CultureInfo("en-GB")
        };

        using (var csv = CsvReader.FromText(csvFile, british))
        {
            Assert.AreEqual(new DateTime(2006, 5, 3), csv.GetRecords<Person>().Single().DateOfBirth);
        }
    }

    [TestMethod]
    public void GivenAQuotedComma_WhenReadingTheRow_ThenTheFieldSurvivesIntact()
    {
        var csvFile = "1,\"Close, Josh\",true,03/05/2006";

        using var csv = CsvReader.FromText(csvFile, new CsvReaderOptions { HasHeader = false });

        var persons = csv.GetRecords<Person>().ToList();

        Assert.AreEqual(1, persons.Count);
        Assert.AreEqual("Close, Josh", persons[0].Name);
    }

    [TestMethod]
    public void GivenACommentLine_WhenCommentPrefixIsNotSet_ThenTheCommentIsReadAsData()
    {
        var csvFile = "1;John;True;03/05/2006\n% a comment line\n2;Steve;False;03/05/2006";

        var options = new CsvReaderOptions
        {
            HasHeader = false,
            Separator = ';'
        };

        using var csv = CsvReader.FromText(csvFile, options);

        Assert.ThrowsExactly<CsvFormatException>(() => csv.GetRecords<Person>().ToList());
    }

    [TestMethod]
    public void GivenACommentLine_WhenCommentPrefixIsSet_ThenTheCommentIsSkipped()
    {
        var csvFile = "1;John;True;03/05/2006\n% a comment line\n2;Steve;False;03/05/2006";

        var options = new CsvReaderOptions
        {
            HasHeader = false,
            Separator = ';',
            CommentPrefix = '%'
        };

        using var csv = CsvReader.FromText(csvFile, options);

        var persons = csv.GetRecords<Person>().ToList();

        Assert.AreEqual(2, persons.Count);
        Assert.AreEqual("Steve", persons[1].Name);
    }

    [TestMethod]
    public void GivenASemicolonFile_WhenSeparatorIsNotSet_ThenItIsDetected()
    {
        var csvFile = "1;John;True;03/05/2006\n2;Steve;False;03/05/2006";

        using var csv = CsvReader.FromText(csvFile, new CsvReaderOptions { HasHeader = false });

        var persons = csv.GetRecords<Person>().ToList();

        Assert.AreEqual(2, persons.Count);
        Assert.AreEqual("Steve", persons[1].Name);
    }

    [TestMethod]
    public void GivenAQuotedComma_WhenSplittingTheLine_ThenSplitBreaksItAndTextFieldParserDoesNot()
    {
        var row = "1,\"Close, Josh\",true,03/05/2006";

        Assert.AreEqual(5, row.Split(',').Length);

        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(row));
        using var parser = new TextFieldParser(stream)
        {
            TextFieldType = FieldType.Delimited,
            HasFieldsEnclosedInQuotes = true
        };

        parser.SetDelimiters(",");

        var fields = parser.ReadFields();

        Assert.IsNotNull(fields);
        Assert.AreEqual(4, fields.Length);
        Assert.AreEqual("Close, Josh", fields[1]);
    }

    [TestMethod]
    public void GivenAnUnconvertibleField_WhenOnRecordErrorReturnsTrue_ThenTheBadRowIsSkipped()
    {
        var csvFile = "1,John,True,03/05/2006\n"
            + "2,Steve,notabool,03/05/2006\n"
            + "3,James,True,03/05/2006";

        using (var csv = CsvReader.FromText(csvFile, new CsvReaderOptions { HasHeader = false }))
        {
            Assert.ThrowsExactly<CsvFormatException>(() => csv.GetRecords<Person>().ToList());
        }

        var tolerant = new CsvReaderOptions
        {
            HasHeader = false,
            OnRecordError = error => true
        };

        using (var csv = CsvReader.FromText(csvFile, tolerant))
        {
            var persons = csv.GetRecords<Person>().ToList();

            Assert.AreEqual(2, persons.Count);
            Assert.AreEqual(3, persons[1].Id);
        }
    }

    [TestMethod]
    public void GivenTheReaderIsDisposed_WhenTheSequenceIsEnumeratedLater_ThenItThrows()
    {
        IEnumerable<Person> persons;

        using (var csv = CsvReader.FromText("1,John,True,03/05/2006", new CsvReaderOptions { HasHeader = false }))
        {
            persons = csv.GetRecords<Person>();
        }

        Assert.ThrowsExactly<ObjectDisposedException>(() => persons.ToList());
    }
}
