namespace ExamPlatform.Models;

public class Exam
{
    public int Id { get; set; }
    public int CourseId { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public int DurationMinutes { get; set; } = 30;
    public bool IsPublished { get; set; }
    public DateTime CreatedAt { get; set; }

    public override string ToString() => Title;
}
