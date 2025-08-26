using System.Data;
using Npgsql;

public class ConnectionRepository
{
    private readonly DatabaseService _dbService;


    public ConnectionRepository(DatabaseService dbService)
    {
        _dbService = dbService;
    }

    public void AddConnection(Connection connection)
    {
        var parameters = new Dictionary<string, object>
    {
        { "p_user_id", connection.UserId },
        { "p_name", connection.Name },
        { "p_vpn", connection.Vpn ?? "GCP" },
        { "p_org", connection.Org },
        { "p_sql_server", connection.SqlServer },
        { "p_connection_string", connection.ConnectionString },
        { "p_encrypted_connection_string", connection.EncryptedConnectionString },
        { "p_custom_query", connection.CustomQuery }
    };

        _dbService.ExecuteNonQueryProcedure("sp_add_connection", parameters);
    }


    public Connection? GetByName(string name, int userId)
    {
        var parameters = new Dictionary<string, object>
    {
        { "p_name", name },
        { "p_user_id", userId }
    };

        var result = _dbService.ExecuteFunction("fn_get_connection_by_name", parameters);

        if (result.Rows.Count > 0)
        {
            var row = result.Rows[0];
            return new Connection
            {
                Id = Convert.ToInt32(row["id"]),
                UserId = Convert.ToInt32(row["user_id"]),
                Name = row["name"].ToString(),
                Vpn = row["vpn"].ToString(),
                Org = Convert.ToBoolean(row["org"]),
                SqlServer = Convert.ToBoolean(row["sql_server"]),
                ConnectionString = row["connection_string"]?.ToString(),
                EncryptedConnectionString = row["encrypted_connection_string"]?.ToString(),
                CustomQuery = row["custom_query"]?.ToString()
            };
        }

        return null;
    }


    public List<Connection> GetAllConnections(int userId)
    {
        var parameters = new Dictionary<string, object>
    {
        { "p_user_id", userId }
    };

        var result = _dbService.ExecuteFunction("fn_get_all_connections", parameters);
        var connections = new List<Connection>();

        foreach (DataRow row in result.Rows)
        {
            var connection = new Connection
            {
                Id = Convert.ToInt32(row["id"]),
                UserId = Convert.ToInt32(row["user_id"]),
                Name = row["name"].ToString(),
                Vpn = row["vpn"].ToString(),
                Org = Convert.ToBoolean(row["org"]),
                SqlServer = Convert.ToBoolean(row["sql_server"]),
                ConnectionString = row["connection_string"] == DBNull.Value ? null : row["connection_string"].ToString(),
                EncryptedConnectionString = row["encrypted_connection_string"] == DBNull.Value ? null : row["encrypted_connection_string"].ToString(),
                CustomQuery = row["custom_query"] == DBNull.Value ? null : row["custom_query"].ToString()
            };

            connections.Add(connection);
        }

        return connections;
    }



    public bool ConnectionExists(int userId, string name, string vpn, bool org, bool sqlServer)
    {
        var parameters = new Dictionary<string, object>
    {
        { "p_user_id", userId },
        { "p_name", name },
        { "p_vpn", vpn },
        { "p_org", org },
        { "p_sql_server", sqlServer }
    };

        var result = _dbService.ExecuteFunction("fn_connection_exists", parameters);

        return result.Rows.Count > 0 && Convert.ToBoolean(result.Rows[0][0]);
    }


}
