public class QueryMessage
{
  public List<string> Emails { get; set; } = new();
  public string Query { get; set; } = "";
  public string Status { get; set; } = "";
  public string Result { get; set; } = "";
}
