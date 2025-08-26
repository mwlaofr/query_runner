using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http; // Necessário para usar HttpContext.Session

[ApiController]
[Route("api/users")]
public class UserController : ControllerBase
{
  private readonly UserService _userService;

  public UserController(UserService userService)
  {
    _userService = userService;
  }

  [HttpPost("register")]
  public IActionResult Register([FromBody] RegisterRequest request)
  {
    try
    {
      _userService.Register(request.Name, request.Email, request.Password);
      return Ok(new { message = "Usuário registrado com sucesso!" });
    }
    catch (Exception ex)
    {
      return BadRequest(new { error = ex.Message });
    }
  }

  [HttpPost("login")]
  public IActionResult Login([FromBody] LoginRequest request)
  {
    try
    {
      var user = _userService.Login(request.Email, request.Password);
      if (user == null)
        return Unauthorized(new { error = "Credenciais inválidas." });

      // Salva o ID do usuário na sessão
      HttpContext.Session.SetInt32("UserId", user.Id);

      return Ok(new { message = "Login realizado com sucesso!", user = new { user.Id, user.Name, user.Email } });
    }
    catch (Exception ex)
    {
      // Logar o erro (se tiver logging), ou retornar o erro para ver no Postman por enquanto
      return StatusCode(500, new { error = "Erro interno.", details = ex.Message });
    }
  }
}
