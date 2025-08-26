using System.Data;

namespace QueryRunner
{
    public class QueryResult
    {
        public string DatabaseName { get; set; } = "";
        public DataTable Result { get; set; } = new DataTable();
    }
}
