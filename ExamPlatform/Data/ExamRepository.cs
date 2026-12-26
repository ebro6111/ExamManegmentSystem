using System.Data;
using System.Data.SqlClient;
using ExamPlatform.Models;
using static ExamPlatform.Data.DatabaseHelper;

namespace ExamPlatform.Data;

public class ExamRepository
{
    private const string Cols = "Id, CourseId, Title, Description, DurationMinutes, IsPublished, CreatedAt";

    private static Exam Map(SqlDataReader r) => new()
    {
        Id = r.GetInt32(0),
        CourseId = r.GetInt32(1),
        Title = r.GetString(2),
        Description = r.IsDBNull(3) ? "" : r.GetString(3),
        DurationMinutes = r.GetInt32(4),
        IsPublished = r.GetBoolean(5),
        CreatedAt = r.GetDateTime(6)
    };

    public DataTable GetTable(int? teacherId) => Table(@"
        SELECT e.Id, e.Title, c.Name AS Course, e.DurationMinutes AS Duration,
               (SELECT COUNT(*) FROM Questions q WHERE q.ExamId=e.Id) AS Questions,
               (SELECT COUNT(*) FROM ExamSessions s WHERE s.ExamId=e.Id) AS Attempts,
               CASE WHEN e.IsPublished=1 THEN 'Yes' ELSE 'No' END AS Published
        FROM Exams e JOIN Courses c ON c.Id=e.CourseId
        WHERE (@t IS NULL OR c.TeacherId=@t)
        ORDER BY e.CreatedAt DESC", PI("@t", teacherId));

    public Exam? GetById(int id) =>
        Query($"SELECT {Cols} FROM Exams WHERE Id=@id", Map, P("@id", id)).FirstOrDefault();

    public int Create(Exam e) => Convert.ToInt32(Scalar(@"
        INSERT INTO Exams(CourseId, Title, Description, DurationMinutes, IsPublished)
        OUTPUT INSERTED.Id VALUES(@c, @t, @d, @m, 0)",
        P("@c", e.CourseId), P("@t", e.Title), P("@d", e.Description), P("@m", e.DurationMinutes)));

    public void Update(Exam e) => Execute(
        "UPDATE Exams SET CourseId=@c, Title=@t, Description=@d, DurationMinutes=@m WHERE Id=@id",
        P("@c", e.CourseId), P("@t", e.Title), P("@d", e.Description), P("@m", e.DurationMinutes), P("@id", e.Id));

    public void SetPublished(int id, bool published) =>
        Execute("UPDATE Exams SET IsPublished=@p WHERE Id=@id", P("@p", published), P("@id", id));

    public void Delete(int id) => Execute(@"
        SET XACT_ABORT ON;
        BEGIN TRAN;
        DELETE FROM Answers WHERE SessionId IN (SELECT Id FROM ExamSessions WHERE ExamId=@id);
        DELETE FROM ExamSessions WHERE ExamId=@id;
        DELETE FROM Options WHERE QuestionId IN (SELECT Id FROM Questions WHERE ExamId=@id);
        DELETE FROM Questions WHERE ExamId=@id;
        DELETE FROM Exams WHERE Id=@id;
        COMMIT;", P("@id", id));

    /// <summary>Published exams of enrolled, active courses that the student has not completed yet.</summary>
    public DataTable GetAvailableForStudent(int studentId) => Table(@"
        SELECT e.Id AS ExamId, e.Title AS Exam, c.Name AS Course, e.DurationMinutes AS Duration,
               (SELECT COUNT(*) FROM Questions q WHERE q.ExamId=e.Id) AS Questions,
               CASE WHEN s.Id IS NULL THEN 'Not started' ELSE 'In progress' END AS Status
        FROM Exams e
        JOIN Courses c ON c.Id=e.CourseId
        JOIN Enrollments en ON en.CourseId=c.Id AND en.StudentId=@u
        LEFT JOIN ExamSessions s ON s.ExamId=e.Id AND s.StudentId=@u
        WHERE e.IsPublished=1 AND c.IsActive=1
          AND (s.Id IS NULL OR s.Status='InProgress')
        ORDER BY e.Title", P("@u", studentId));
}
