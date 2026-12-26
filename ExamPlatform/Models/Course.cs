namespace ExamPlatform.Models;

public class Course
{
    public int Id { get; set; }
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public int? TeacherId { get; set; }
    public bool IsActive { get; set; } = true;

    public override string ToString() => $"{Code} - {Name}";
}
