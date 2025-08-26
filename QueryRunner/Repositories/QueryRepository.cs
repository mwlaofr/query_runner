using System.Data;
using Npgsql;

namespace QueryRunner
{
    public class QueryRepository
    {

        private readonly DatabaseService _dbService;

        public QueryRepository(DatabaseService dbService)
        {
            _dbService = dbService;
        }

        public void SaveQuery(SavedQuery savedQuery)
        {
            var parameters = new Dictionary<string, object>
    {
        { "p_user_id", savedQuery.UserId },
        { "p_name", savedQuery.Name },
        { "p_sql", savedQuery.Sql }
    };

            _dbService.ExecuteNonQueryProcedure("sp_save_query", parameters); // Se estiver como PROCEDURE, mude para ExecuteNonQueryProcedure
        }

        public List<SavedQuery> GetSavedQueries(int userId)
        {
            var parameters = new Dictionary<string, object>
    {
        { "p_user_id", userId }
    };

            var result = _dbService.ExecuteFunction("fn_get_saved_queries", parameters);
            var queries = new List<SavedQuery>();

            foreach (DataRow row in result.Rows)
            {
                queries.Add(new SavedQuery
                {
                    Id = Convert.ToInt32(row["id"]),
                    Name = row["name"].ToString(),
                    Sql = row["sql"].ToString()
                });
            }

            return queries;
        }
    }
}
