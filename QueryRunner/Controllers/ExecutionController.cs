using Microsoft.AspNetCore.Mvc;
using System.Data;
using QueryRunner;

[ApiController]
[Route("api/executions")]
public class ExecutionController : ControllerBase
{
  private readonly IHttpContextAccessor _httpContextAccessor;
  private readonly ConnectionRepository _connectionRepo;
  private readonly QueryRepository _queryRepo;
  private readonly ExecutionRepository _executionRepo;
  private readonly UserRepository _userRepo;

  // Coloque aqui suas querys padrões para sqlComOrg e sqlSemOrg
  private readonly string vpnEmUso = "GCP";
  private readonly string dataInicial = "2025-03-01 00:00:00";
  private readonly string dataFinal = "2025-03-31 23:59:59";

  private static readonly string sqlSemOrg =
      "SELECT SRV.SERVANL_NM as WorkFlow, LR.SERVANL_CD As Alias ,COUNT(distinct TRS_ID) as TOTAL " +
      "FROM tbLOG_REQUISICAO LR INNER JOIN TBSERVICOANALISE SRV ON SRV.SERVANL_CD = LR.SERVANL_CD " +
      "WHERE LR.LOGREQ_DH BETWEEN '{0}' AND '{1}' " +
      "GROUP BY SRV.SERVANL_NM,LR.SERVANL_CD;";

  private static readonly string sqlComOrg =
      "SELECT ORG.ORG_CD, ORG.ORG_NM, SRV.SERVANL_NM as WorkFlow, LR.SERVANL_CD As Alias ,COUNT(distinct TRS_ID) as TOTAL " +
      "FROM tbLOG_REQUISICAO LR INNER JOIN TBSERVICOANALISE SRV ON SRV.SERVANL_CD = LR.SERVANL_CD " +
      "INNER JOIN TBORGANIZACAO ORG ON ORG.ORG_CD = LR.ORG_CD " +
      "WHERE LR.LOGREQ_DH BETWEEN '{0}' AND '{1}' " +
      "GROUP BY ORG.ORG_CD, ORG.ORG_NM, SRV.SERVANL_NM, LR.SERVANL_CD;";

  public ExecutionController(
      IHttpContextAccessor httpContextAccessor,
      ConnectionRepository connectionRepo,
      QueryRepository queryRepo,
      ExecutionRepository executionRepo,
      UserRepository userRepo)

  {
    _httpContextAccessor = httpContextAccessor;
    _connectionRepo = connectionRepo;
    _queryRepo = queryRepo;
    _executionRepo = executionRepo;
    _userRepo = userRepo;
  }

  [HttpPost]
  public IActionResult ExecuteQuery([FromBody] ExecutionRequest request)
  {
    var userId = _httpContextAccessor.HttpContext.Session.GetInt32("UserId");
    if (userId == null) return Unauthorized("Usuário não autenticado.");

    var allQueries = _queryRepo.GetSavedQueries(userId.Value)
                               .Where(q => request.QueryIds.Contains(q.Id))
                               .ToList();

    if (!allQueries.Any()) return BadRequest("Nenhuma query válida encontrada.");

    var userConnections = _connectionRepo.GetAllConnections(userId.Value);
    var selectedConnections = userConnections
                                .Where(c => request.ConnectionIds.Contains(c.Id))
                                .ToList();

    if (!selectedConnections.Any()) return BadRequest("Nenhuma conexão válida selecionada.");

    var user = _userRepo.GetById(userId.Value);
    var emailsToNotify = request.Emails != null && request.Emails.Any()
        ? request.Emails
        : new List<string> { user.Email };

    var publisher = new RabbitMqPublisher("localhost", "query-results");

    foreach (var query in allQueries)
    {
      int executionId = _executionRepo.CreateExecution(userId.Value, query.Id);
      List<string> csvLines = new();

      foreach (var conn in selectedConnections)
      {
        try
        {
          var decryptedConn = CryptoHelper.Decrypt(conn.EncryptedConnectionString);

          var config = new DatabaseConfig
          {
            Name = conn.Name,
            ConnectionString = decryptedConn,
            SqlServer = conn.SqlServer,
            Vpn = conn.Vpn,
            Org = conn.Org,
            CustomQuery = query.Sql,
          };

          string sqlToExecute = string.IsNullOrEmpty(config.CustomQuery)
              ? (config.Org ? sqlComOrg : sqlSemOrg)
              : config.CustomQuery;

          QueryResult queryResult = config.SqlServer
              ? QueryService.ExecuteQuery(config, sqlToExecute)
              : QueryService.ExecuteQueryPsql(config, sqlToExecute);

          DataTable result = queryResult.Result;

          CsvHelper.GenerateDataTableAsCsv(config.Name, result, csvLines);

          _executionRepo.AddExecutionConnection(
              executionId,
              conn.Id,
              true,
              "Executado com sucesso",
              ""
          );
        }
        catch (Exception ex)
        {
          _executionRepo.AddExecutionConnection(
              executionId,
              conn.Id,
              false,
              "",
              ex.Message
          );
        }
      }

      CsvHelper.SaveDataTableAsCsv(csvLines, $"Execucao_{executionId}_Query_{query.Id}.csv");

      var executionConnections = _executionRepo.GetExecutionConnections(executionId);
      bool success = executionConnections.All(e => e.Success);

      var message = new QueryMessage
      {
        Emails = emailsToNotify,
        Query = query.Sql,
        Status = success ? "Success" : "Error",
        Result = success
              ? "Query executada com sucesso em todas as conexões."
              : "A query falhou em uma ou mais conexões. Verifique o histórico para detalhes."
      };

      publisher.Publish(message);
    }

    return Ok("✅ Todas as execuções foram concluídas.");
  }


  [HttpGet("history")]
  public IActionResult GetExecutionHistory()
  {
    var userId = _httpContextAccessor.HttpContext.Session.GetInt32("UserId");
    if (userId == null)
    {
      return Unauthorized("Usuário não autenticado.");
    }

    var history = _executionRepo.GetExecutionHistory(userId.Value);
    return Ok(history);
  }

}
