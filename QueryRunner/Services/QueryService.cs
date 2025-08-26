using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Npgsql;

namespace QueryRunner
{
    internal class QueryService
    {
        public static QueryResult ExecuteQuery(DatabaseConfig config, string sql)
        {
            using var conn = new SqlConnection(config.ConnectionString);
            conn.Open(); // Mantém a conexão aberta
            using var cmd = new SqlCommand(sql, conn)
            {
                CommandTimeout = 0, // aguarda indefinidamente
            };
            using var reader = cmd.ExecuteReader();
            var dt = new DataTable();
            dt.Load(reader);
            return new QueryResult { DatabaseName = config.Name, Result = dt };
        }

        public static QueryResult ExecuteQueryPsql(DatabaseConfig config, string sql)
        {
            using var conn = new NpgsqlConnection(config.ConnectionString);
            conn.Open();

            using var cmd = new NpgsqlCommand(sql, conn)
            {
                CommandTimeout = 0, // espera indefinidamente
            };

            using var reader = cmd.ExecuteReader();
            var dt = new DataTable();
            dt.Load(reader);

            return new QueryResult { DatabaseName = config.Name, Result = dt };
        }
    }
}
