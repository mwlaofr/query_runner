public class ExecutionHistory
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string ConnectionName { get; set; }
    public string QueryUsed { get; set; }
    public DateTime ExecutedAt { get; set; }
    public bool Success { get; set; }
    public string ErrorMessage { get; set; }
}
