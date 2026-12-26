namespace ExamPlatform.Models;

public class ExamSession
{
    public int Id { get; set; }
    public int ExamId { get; set; }
    public int StudentId { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime? SubmittedAt { get; set; }
    public string Status { get; set; } = SessionStatus.InProgress;
    public decimal Score { get; set; }
}
