public class ExecutionRequest
{
  public List<int> QueryIds { get; set; } = new();
  public List<int> ConnectionIds { get; set; } = new();
  public List<string>? Emails { get; set; }
}
