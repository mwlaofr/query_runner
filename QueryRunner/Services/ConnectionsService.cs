public class ConnectionService
{
  private readonly ConnectionRepository _connectionRepo;

  public ConnectionService(ConnectionRepository connectionRepo)
  {
    _connectionRepo = connectionRepo;
  }

  public void CreateConnection(ConnectionDto dto, int userId)
  {
    var connString =
        $"Host={dto.Host};Database={dto.Name};Username={dto.Username};Password={dto.Password};";
    var encrypted = CryptoHelper.Encrypt(connString);

    var novaConn = new Connection
    {
      UserId = userId,
      Name = dto.Name,
      Vpn = dto.Vpn ?? "GCP",
      Org = dto.Org,
      SqlServer = dto.SqlServer,
      ConnectionString = connString,
      EncryptedConnectionString = encrypted,
    };

    _connectionRepo.AddConnection(novaConn);
  }
}
