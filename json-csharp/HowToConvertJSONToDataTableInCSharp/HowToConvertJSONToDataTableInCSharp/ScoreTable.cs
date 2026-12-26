using System.Data;

namespace HowToConvertJSONToDataTableInCSharp
{
    public class ScoreTable : DataTable
    {
        public ScoreTable()
        {
            Columns.Add("FirstName", typeof(string));
            Columns.Add("Score", typeof(decimal));
        }
    }
}