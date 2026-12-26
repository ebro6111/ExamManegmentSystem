namespace ExamPlatform.Models;

public class Question
{
    public int Id { get; set; }
    public int ExamId { get; set; }
    public string QuestionText { get; set; } = "";
    public string QType { get; set; } = QuestionTypes.Mcq;
    public decimal Points { get; set; } = 1;
    public int OrderNo { get; set; }
    public List<Option> Options { get; set; } = new();
}
