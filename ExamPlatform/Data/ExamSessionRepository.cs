using System.Data;
using System.Data.SqlClient;
using ExamPlatform.Models;
using static ExamPlatform.Data.DatabaseHelper;

namespace ExamPlatform.Data;

public class ExamSessionRepository
{
    private const string Cols = "Id, ExamId, StudentId, StartedAt, SubmittedAt, Status, Score";

    private static ExamSession Map(SqlDataReader r) => new()
    {
        Id = r.GetInt32(0),
        ExamId = r.GetInt32(1),
        StudentId = r.GetInt32(2),
        StartedAt = r.GetDateTime(3),
        SubmittedAt = r.IsDBNull(4) ? null : r.GetDateTime(4),
        Status = r.GetString(5),
        Score = r.GetDecimal(6)
    };

    public ExamSession? GetByExamStudent(int examId, int studentId) =>
        Query($"SELECT {Cols} FROM ExamSessions WHERE ExamId=@e AND StudentId=@s", Map,
              P("@e", examId), P("@s", studentId)).FirstOrDefault();

    public ExamSession? GetById(int id) =>
        Query($"SELECT {Cols} FROM ExamSessions WHERE Id=@id", Map, P("@id", id)).FirstOrDefault();

    public bool HasSessions(int examId) =>
        Convert.ToInt32(Scalar("SELECT COUNT(*) FROM ExamSessions WHERE ExamId=@e", P("@e", examId))) > 0;

    /// <summary>
    /// Enforces the exam rules (published, enrolled, one attempt) and returns the
    /// existing in-progress session (resume) or a new one.
    /// </summary>
    public ExamSession? StartOrResume(int examId, int studentId, out string? error)
    {
        error = null;
        var exam = new ExamRepository().GetById(examId);
        if (exam == null || !exam.IsPublished)
        {
            error = "This exam is not published.";
            return null;
        }

        int enrolled = Convert.ToInt32(Scalar(@"
            SELECT COUNT(*) FROM Enrollments en JOIN Courses c ON c.Id = en.CourseId
            WHERE en.StudentId=@s AND c.Id=@c AND c.IsActive=1",
            P("@s", studentId), P("@c", exam.CourseId)));
        if (enrolled == 0)
        {
            error = "You are not enrolled in the course of this exam.";
            return null;
        }

        int qCount = Convert.ToInt32(Scalar("SELECT COUNT(*) FROM Questions WHERE ExamId=@e", P("@e", examId)));
        if (qCount == 0)
        {
            error = "This exam has no questions yet.";
            return null;
        }

        var existing = GetByExamStudent(examId, studentId);
        if (existing != null)
        {
            if (existing.Status != SessionStatus.InProgress)
            {
                error = "You have already taken this exam (one attempt only).";
                return null;
            }
            return existing;
        }

        try
        {
            int id = Convert.ToInt32(Scalar(@"
                INSERT INTO ExamSessions(ExamId, StudentId, StartedAt, Status)
                OUTPUT INSERTED.Id VALUES(@e, @s, SYSDATETIME(), 'InProgress')",
                P("@e", examId), P("@s", studentId)));
            return GetById(id);
        }
        catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
        {
            // Unique key (ExamId, StudentId): created in parallel.
            return GetByExamStudent(examId, studentId);
        }
    }

    /// <summary>Submit: close the session, auto-grade MCQs, compute score and status.</summary>
    public void FinalizeSession(int sessionId)
    {
        Execute("UPDATE ExamSessions SET SubmittedAt=SYSDATETIME(), Status='Submitted' WHERE Id=@s AND Status='InProgress'",
            P("@s", sessionId));
        new AnswerRepository().AutoGrade(sessionId);
        RecalculateScore(sessionId);
    }

    /// <summary>Score = sum of awarded points; status Graded when nothing is pending.</summary>
    public void RecalculateScore(int sessionId) => Execute(@"
        UPDATE ExamSessions SET
            Score = ISNULL((SELECT SUM(ISNULL(PointsAwarded, 0)) FROM Answers WHERE SessionId=@s), 0),
            Status = CASE WHEN EXISTS (SELECT 1 FROM Answers WHERE SessionId=@s AND IsGraded=0)
                          THEN 'Submitted' ELSE 'Graded' END
        WHERE Id=@s AND Status <> 'InProgress'", P("@s", sessionId));

    public DataTable GetResultsTable(int? teacherId) => Table(@"
        SELECT s.Id AS SessionId, u.FullName AS Student, c.Name AS Course, e.Title AS Exam,
               s.SubmittedAt AS Submitted, s.Score,
               (SELECT ISNULL(SUM(Points), 0) FROM Questions q WHERE q.ExamId=e.Id) AS MaxScore,
               s.Status
        FROM ExamSessions s
        JOIN Exams e ON e.Id = s.ExamId
        JOIN Courses c ON c.Id = e.CourseId
        JOIN Users u ON u.Id = s.StudentId
        WHERE s.Status <> 'InProgress' AND (@t IS NULL OR c.TeacherId = @t)
        ORDER BY s.SubmittedAt DESC", PI("@t", teacherId));

    public DataTable GetStudentResults(int studentId) => Table(@"
        SELECT s.Id AS SessionId, e.Title AS Exam, c.Name AS Course, s.SubmittedAt AS Submitted, s.Score,
               (SELECT ISNULL(SUM(Points), 0) FROM Questions q WHERE q.ExamId=e.Id) AS MaxScore,
               s.Status
        FROM ExamSessions s
        JOIN Exams e ON e.Id = s.ExamId
        JOIN Courses c ON c.Id = e.CourseId
        WHERE s.StudentId=@u AND s.Status <> 'InProgress'
        ORDER BY s.SubmittedAt DESC", P("@u", studentId));

    public DataTable GetSummary(int sessionId) => Table(@"
        SELECT u.FullName AS Student, c.Name AS Course, e.Title AS Exam, s.Score, s.Status, s.StudentId,
               (SELECT ISNULL(SUM(Points), 0) FROM Questions q WHERE q.ExamId=e.Id) AS MaxScore
        FROM ExamSessions s
        JOIN Exams e ON e.Id = s.ExamId
        JOIN Courses c ON c.Id = e.CourseId
        JOIN Users u ON u.Id = s.StudentId
        WHERE s.Id=@s", P("@s", sessionId));
}
