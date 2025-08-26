using Microsoft.AspNetCore.Mvc;
using System.Data;
using QueryRunner;

[ApiController]
[Route("api/queries")]
public class QueryController : ControllerBase
{
  private readonly IHttpContextAccessor _httpContextAccessor;
  private readonly QueryRepository _queryRepo;

  public QueryController(IHttpContextAccessor httpContextAccessor, QueryRepository queryRepo)
  {
    _httpContextAccessor = httpContextAccessor;
    _queryRepo = queryRepo;
  }

  [HttpPost]
  public IActionResult SaveQuery([FromBody] SavedQuery request)
  {
    var userId = _httpContextAccessor.HttpContext.Session.GetInt32("UserId");
    if (userId == null) return Unauthorized("Usuário não autenticado.");

    request.UserId = userId.Value;
    request.CreatedAt = DateTime.UtcNow;

    _queryRepo.SaveQuery(request);
    return Ok("✅ Query salva com sucesso.");
  }

  [HttpGet]
  public IActionResult GetSavedQueries()
  {
    var userId = _httpContextAccessor.HttpContext.Session.GetInt32("UserId");
    if (userId == null) return Unauthorized("Usuário não autenticado.");

    var queries = _queryRepo.GetSavedQueries(userId.Value);
    return Ok(queries);
  }

}
