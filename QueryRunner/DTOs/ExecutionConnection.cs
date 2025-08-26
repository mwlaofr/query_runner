public class ExecutionConnection
{
  public int Id { get; set; }
  public int ExecutionId { get; set; }
  public int ConnectionId { get; set; }
  public bool Success { get; set; }
  public string ErrorMessage { get; set; }
}
