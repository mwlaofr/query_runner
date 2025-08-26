public class UserService
{
  private readonly UserRepository _userRepository;

  public UserService(UserRepository userRepository)
  {
    _userRepository = userRepository;
  }

  public void Register(string name, string email, string password)
  {
    var existingUser = _userRepository.GetByEmail(email);
    if (existingUser != null)
    {
      throw new Exception("Já existe um usuário com esse email.");
    }

    var newUser = new User
    {
      Name = name,
      Email = email,
      PasswordHash = PasswordHasher.HashPassword(password),
    };

    _userRepository.AddUser(newUser);
  }

  public User? Login(string email, string password)
  {
    return _userRepository.Authenticate(email, password);
  }
}
