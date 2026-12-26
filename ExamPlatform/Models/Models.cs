namespace ExamPlatform.Models;

public static class Roles
{
    public const string Admin = "Admin";
    public const string Teacher = "Teacher";
    public const string Student = "Student";
}

public static class QuestionTypes
{
    public const string Mcq = "MCQ";
    public const string Essay = "Essay";
}

public static class SessionStatus
{
    public const string InProgress = "InProgress";
    public const string Submitted = "Submitted";
    public const string Graded = "Graded";
}
