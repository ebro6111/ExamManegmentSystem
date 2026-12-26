namespace ExamPlatform.Models;

public class Answer
{
    public int Id { get; set; }
    public int SessionId { get; set; }
    public int QuestionId { get; set; }
    public int? SelectedOptionId { get; set; }
    public string? EssayText { get; set; }
    public decimal? PointsAwarded { get; set; }
    public bool IsGraded { get; set; }
}
