using System.Data;
using System.Data.SqlClient;
using ExamPlatform.Models;
using static ExamPlatform.Data.DatabaseHelper;

namespace ExamPlatform.Data;

public class AnswerRepository
{
    public List<Answer> GetBySession(int sessionId) => Query(
        "SELECT Id, SessionId, QuestionId, SelectedOptionId, EssayText, PointsAwarded, IsGraded FROM Answers WHERE SessionId=@s",
        r => new Answer
        {
            Id = r.GetInt32(0),
            SessionId = r.GetInt32(1),
            QuestionId = r.GetInt32(2),
            SelectedOptionId = r.IsDBNull(3) ? null : r.GetInt32(3),
            EssayText = r.IsDBNull(4) ? null : r.GetString(4),
            PointsAwarded = r.IsDBNull(5) ? null : r.GetDecimal(5),
            IsGraded = r.GetBoolean(6)
        }, P("@s", sessionId));

    /// <summary>Upsert an answer (auto-save). Ignored when the session is no longer in progress.</summary>
    public void SaveAnswer(int sessionId, int questionId, int? optionId, string? essay) => Execute(@"
        IF NOT EXISTS (SELECT 1 FROM ExamSessions WHERE Id=@s AND Status='InProgress') RETURN;
        UPDATE Answers SET SelectedOptionId=@o, EssayText=@t WHERE SessionId=@s AND QuestionId=@q;
        IF @@ROWCOUNT = 0
            INSERT INTO Answers(SessionId, QuestionId, SelectedOptionId, EssayText, IsGraded)
            VALUES(@s, @q, @o, @t, 0);",
        P("@s", sessionId), P("@q", questionId), PI("@o", optionId), P("@t", essay));

    /// <summary>Creates missing answer rows, grades MCQs, and zero-grades blank essays.</summary>
    public void AutoGrade(int sessionId) => Execute(@"
        INSERT INTO Answers(SessionId, QuestionId, IsGraded)
        SELECT @s, q.Id, 0 FROM Questions q
        WHERE q.ExamId = (SELECT ExamId FROM ExamSessions WHERE Id=@s)
          AND NOT EXISTS (SELECT 1 FROM Answers a WHERE a.SessionId=@s AND a.QuestionId=q.Id);

        UPDATE a SET PointsAwarded = CASE WHEN o.IsCorrect = 1 THEN q.Points ELSE 0 END, IsGraded = 1
        FROM Answers a
        JOIN Questions q ON q.Id = a.QuestionId
        LEFT JOIN Options o ON o.Id = a.SelectedOptionId AND o.QuestionId = q.Id
        WHERE a.SessionId=@s AND q.QType='MCQ';

        UPDATE a SET PointsAwarded = 0, IsGraded = 1
        FROM Answers a JOIN Questions q ON q.Id = a.QuestionId
        WHERE a.SessionId=@s AND q.QType='Essay'
          AND (a.EssayText IS NULL OR LTRIM(RTRIM(a.EssayText)) = '');",
        P("@s", sessionId));

    public DataTable GetPendingEssays(int? teacherId) => Table(@"
        SELECT a.Id AS AnswerId, u.FullName AS Student, c.Name AS Course, e.Title AS Exam,
               q.QuestionText AS Question, q.Points AS MaxPoints, a.EssayText
        FROM Answers a
        JOIN ExamSessions s ON s.Id = a.SessionId
        JOIN Questions q ON q.Id = a.QuestionId
        JOIN Exams e ON e.Id = s.ExamId
        JOIN Courses c ON c.Id = e.CourseId
        JOIN Users u ON u.Id = s.StudentId
        WHERE a.IsGraded = 0 AND q.QType = 'Essay' AND s.Status <> 'InProgress'
          AND (@t IS NULL OR c.TeacherId = @t)
        ORDER BY s.SubmittedAt", PI("@t", teacherId));

    public void Grade(int answerId, decimal points)
    {
        Execute("UPDATE Answers SET PointsAwarded=@p, IsGraded=1 WHERE Id=@a",
            P("@p", points), P("@a", answerId));
        object? sid = Scalar("SELECT SessionId FROM Answers WHERE Id=@a", P("@a", answerId));
        if (sid != null) new ExamSessionRepository().RecalculateScore(Convert.ToInt32(sid));
    }

    public DataTable GetReview(int sessionId) => Table(@"
        SELECT q.OrderNo AS No, q.QuestionText, q.QType,
               CASE WHEN q.QType='MCQ' THEN ISNULL(so.OptionText, '(no answer)')
                    ELSE ISNULL(NULLIF(a.EssayText, ''), '(no answer)') END AS YourAnswer,
               CASE WHEN q.QType='MCQ'
                    THEN (SELECT STRING_AGG(o2.OptionText, '; ') FROM Options o2
                          WHERE o2.QuestionId=q.Id AND o2.IsCorrect=1)
                    ELSE '' END AS CorrectAnswer,
               CASE WHEN a.IsGraded = 1 THEN CAST(a.PointsAwarded AS NVARCHAR(20)) ELSE 'Pending' END AS Awarded,
               q.Points AS MaxPoints
        FROM Questions q
        LEFT JOIN Answers a ON a.QuestionId = q.Id AND a.SessionId = @s
        LEFT JOIN Options so ON so.Id = a.SelectedOptionId
        WHERE q.ExamId = (SELECT ExamId FROM ExamSessions WHERE Id=@s)
        ORDER BY q.OrderNo, q.Id", P("@s", sessionId));
}
