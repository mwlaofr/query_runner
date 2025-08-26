using System.Data;
using Npgsql;

public class ExecutionRepository
{
  private readonly DatabaseService _db;

  public ExecutionRepository(DatabaseService db)
  {
    _db = db;
  }

  public int CreateExecution(int userId, int queryId)
  {
    var parameters = new Dictionary<string, object>
    {
        { "p_user_id", userId },
        { "p_query_id", queryId },
        { "p_execution_id", DBNull.Value } // parâmetro de saída
    };

    return _db.ExecuteProcedureWithReturn("sp_create_execution", parameters, "p_execution_id");
  }


  public void AddExecutionConnection(int executionId, int connectionId, bool success, string result, string errorMessage)
  {
    var parameters = new Dictionary<string, object>
    {
        { "p_execution_id", executionId },
        { "p_connection_id", connectionId },
        { "p_success", success },
        { "p_result", result ?? (object)DBNull.Value },
        { "p_error_message", errorMessage ?? (object)DBNull.Value }
    };

    _db.ExecuteNonQueryProcedure("sp_add_execution_connection", parameters);
  }


  public List<ExecutionHistory> GetExecutionHistory(int userId)
  {
    var parameters = new Dictionary<string, object> { { "p_user_id", userId } };
    var result = _db.ExecuteFunction("fn_get_execution_history", parameters);

    var history = new List<ExecutionHistory>();
    foreach (DataRow row in result.Rows)
    {
      history.Add(new ExecutionHistory
      {
        Id = Convert.ToInt32(row["id"]),
        UserId = Convert.ToInt32(row["user_id"]),
        ExecutedAt = Convert.ToDateTime(row["executed_at"]),
        QueryUsed = row["query_name"].ToString(),
        ConnectionName = row["connection_name"].ToString(),
        Success = Convert.ToBoolean(row["success"]),
        ErrorMessage = row["error_message"]?.ToString() ?? ""
      });
    }

    return history;
  }



  public List<ExecutionConnection> GetExecutionConnections(int executionId)
  {
    var connections = new List<ExecutionConnection>();

    using var conn = _db.GetConnection();
    var sql = @"SELECT id, execution_id, connection_id, success, error_message FROM execution_connections WHERE execution_id = @execution_id";

    using var cmd = new NpgsqlCommand(sql, conn);
    cmd.Parameters.AddWithValue("execution_id", executionId);

    using var reader = cmd.ExecuteReader();
    while (reader.Read())
    {
      connections.Add(new ExecutionConnection
      {
        Id = reader.GetInt32(0),
        ExecutionId = reader.GetInt32(1),
        ConnectionId = reader.GetInt32(2),
        Success = reader.GetBoolean(3),
        ErrorMessage = reader.IsDBNull(4) ? null : reader.GetString(4)
      });
    }

    return connections;
  }


}
