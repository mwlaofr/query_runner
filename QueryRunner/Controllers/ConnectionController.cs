using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/connections")]
public class ConnectionsController : ControllerBase
{
  private readonly ConnectionRepository _connectionRepo;
  private readonly IHttpContextAccessor _httpContextAccessor;
  private readonly ConnectionService _connectionService;


  public ConnectionsController(
    ConnectionRepository connectionRepo,
    IHttpContextAccessor httpContextAccessor,
    ConnectionService connectionService // <-- aqui
)
  {
    _connectionRepo = connectionRepo;
    _httpContextAccessor = httpContextAccessor;
    _connectionService = connectionService; // <-- aqui também
  }

  [HttpPost("create")]
  public IActionResult CreateConnection([FromBody] ConnectionDto dto)
  {
    // Aqui você pega o userId da sessão (se estiver usando session)
    var userId = _httpContextAccessor.HttpContext.Session.GetInt32("UserId");
    if (userId == null)
    {
      return Unauthorized("Usuário não autenticado.");
    }

    if (_connectionRepo.ConnectionExists(userId.Value, dto.Name, dto.Vpn ?? "GCP", dto.Org, dto.SqlServer))
    {
      return Conflict("Já existe uma conexão com esses dados.");
    }

    _connectionService.CreateConnection(dto, userId.Value);

    return Ok("✅ Conexão cadastrada com sucesso!");
  }

  [HttpGet("list")]
  public IActionResult ListConnections()
  {
    var userId = _httpContextAccessor.HttpContext.Session.GetInt32("UserId");
    if (userId == null)
    {
      return Unauthorized("Usuário não autenticado.");
    }

    var connections = _connectionRepo.GetAllConnections(userId.Value);

    return Ok(connections);
  }

  [HttpGet("{id}")]
  public IActionResult GetConnectionById(int id)
  {
    var userId = _httpContextAccessor.HttpContext.Session.GetInt32("UserId");
    if (userId == null)
    {
      return Unauthorized("Usuário não autenticado.");
    }

    var userConnections = _connectionRepo.GetAllConnections(userId.Value);
    var connection = userConnections.FirstOrDefault(c => c.Id == id);

    if (connection == null)
    {
      return NotFound("Conexão não encontrada.");
    }

    return Ok(connection);
  }

}
