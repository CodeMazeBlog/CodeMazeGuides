using CsvHelper;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using System.Text;
using WritingCSV;

namespace WriteToCsvTests;

[TestClass]
public class WriteToCsvTests
{
    [TestMethod]
    public void GivenListOfPersons_WhenWritingPersonsToCsv_ThenOutputShouldHaveCorrectFormat()
    {
        using var memoryStream = new MemoryStream();
        using (var csv = CsvWriter.Create(memoryStream, leaveOpen: true))
        {
            csv.WriteRecords(WriteMethods.CreatePersons());
        }

        var expected = "Identifier,IsLiving,Name,DateOfBirth\r\n"
            + "1,True,John,2006-03-05\r\n"
            + "2,True,Steve,1998-03-09\r\n"
            + "3,True,James,1994-03-08\r\n";

        Assert.AreEqual(expected, Encoding.UTF8.GetString(memoryStream.ToArray()));
    }
}
