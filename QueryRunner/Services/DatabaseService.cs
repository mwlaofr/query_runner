using System.Data;
using System.Data.SqlClient;
using Npgsql;
using QueryRunner;

public class DatabaseService
{
    private readonly string _connectionString;

    public DatabaseService()
    {
        var dbHost = Environment.GetEnvironmentVariable("DB_HOST");
        var dbPort = Environment.GetEnvironmentVariable("DB_PORT");
        var dbUser = Environment.GetEnvironmentVariable("DB_USER");
        var dbPassword = Environment.GetEnvironmentVariable("DB_PASSWORD");
        var dbDatabase = Environment.GetEnvironmentVariable("DB_DATABASE");

        _connectionString =
            $"Host={dbHost};Port={dbPort};Username={dbUser};Password={dbPassword};Database={dbDatabase}";
    }

    public NpgsqlConnection GetConnection()
    {
        var connection = new NpgsqlConnection(_connectionString);
        connection.Open();
        return connection;
    }

    public void TestConnection()
    {
        try
        {
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                Console.WriteLine("Conexão bem-sucedida ao banco de dados!");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro na conexão: {ex.Message}");
        }
    }


    internal void ExecuteQuery(DatabaseConfig db, string query)
    {
        if (db.SqlServer)
        {
            using (var connection = new SqlConnection(db.ConnectionString))
            {
                connection.Open();
                using (var cmd = new SqlCommand(query, connection))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Console.WriteLine(reader[0]);
                        }
                    }
                }
            }
        }
        else // PostgreSQL
        {
            using (var connection = new NpgsqlConnection(db.ConnectionString))
            {
                connection.Open();
                using (var cmd = new NpgsqlCommand(query, connection))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Console.WriteLine(reader[0]);
                        }
                    }
                }
            }
        }
    }

    //metodos procedure

    public DataTable ExecuteFunction(string functionName, Dictionary<string, object> parameters)
    {
        using var conn = GetConnection();
        using var cmd = conn.CreateCommand();

        var paramList = parameters != null
            ? string.Join(", ", parameters.Select(p => $"{p.Key} => @{p.Key}"))
            : "";

        cmd.CommandText = $"SELECT * FROM {functionName}({paramList})";

        if (parameters != null)
        {
            foreach (var param in parameters)
            {
                cmd.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
            }
        }

        using var adapter = new NpgsqlDataAdapter((NpgsqlCommand)cmd);
        var dataTable = new DataTable();
        adapter.Fill(dataTable);
        return dataTable;
    }


    public void ExecuteNonQueryProcedure(string procedureName, Dictionary<string, object> parameters)
    {
        using var conn = GetConnection();
        using var cmd = new NpgsqlCommand(procedureName, conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        if (parameters != null)
        {
            foreach (var param in parameters)
            {
                cmd.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
            }
        }

        cmd.ExecuteNonQuery();
    }

    public int ExecuteProcedureWithReturn(string procedureName, Dictionary<string, object> parameters, string returnParameter)
    {
        using var conn = GetConnection();
        using var cmd = conn.CreateCommand();

        // Constrói a lista de parâmetros com :param => :param
        var paramList = string.Join(", ", parameters.Select(p => $"{p.Key} => @{p.Key}"));
        cmd.CommandText = $"CALL {procedureName}({paramList})";

        foreach (var param in parameters)
        {
            var p = cmd.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
            if (param.Key == returnParameter)
                p.Direction = ParameterDirection.InputOutput;
        }

        cmd.ExecuteNonQuery();

        return Convert.ToInt32(cmd.Parameters[returnParameter].Value);
    }


}
