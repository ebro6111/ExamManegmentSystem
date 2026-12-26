using System.Data;
using System.Data.SqlClient;
using ExamPlatform.Models;
using static ExamPlatform.Data.DatabaseHelper;

namespace ExamPlatform.Data;

public class QuestionRepository
{
    public List<Question> GetByExam(int examId)
    {
        var questions = Query(
            "SELECT Id, ExamId, QuestionText, QType, Points, OrderNo FROM Questions WHERE ExamId=@e ORDER BY OrderNo, Id",
            r => new Question
            {
                Id = r.GetInt32(0),
                ExamId = r.GetInt32(1),
                QuestionText = r.GetString(2),
                QType = r.GetString(3),
                Points = r.GetDecimal(4),
                OrderNo = r.GetInt32(5)
            }, P("@e", examId));

        var options = Query(@"
            SELECT o.Id, o.QuestionId, o.OptionText, o.IsCorrect
            FROM Options o JOIN Questions q ON q.Id=o.QuestionId
            WHERE q.ExamId=@e ORDER BY o.Id",
            r => new Option
            {
                Id = r.GetInt32(0),
                QuestionId = r.GetInt32(1),
                OptionText = r.GetString(2),
                IsCorrect = r.GetBoolean(3)
            }, P("@e", examId));

        foreach (var q in questions)
            q.Options = options.Where(o => o.QuestionId == q.Id).ToList();
        return questions;
    }

    public DataTable GetTable(int examId) => Table(@"
        SELECT Id, OrderNo AS No, QuestionText AS Question, QType AS Type, Points
        FROM Questions WHERE ExamId=@e ORDER BY OrderNo, Id", P("@e", examId));

    public int Save(Question q)
    {
        int id = q.Id;
        RunInTransaction((c, t) =>
        {
            if (q.Id == 0)
            {
                id = Convert.ToInt32(ExecScalar(c, t, @"
                    INSERT INTO Questions(ExamId, QuestionText, QType, Points, OrderNo)
                    OUTPUT INSERTED.Id
                    SELECT @e, @t, @y, @p, ISNULL(MAX(OrderNo), 0) + 1 FROM Questions WHERE ExamId=@e",
                    P("@e", q.ExamId), P("@t", q.QuestionText), P("@y", q.QType), P("@p", q.Points)));
            }
            else
            {
                Exec(c, t, "UPDATE Questions SET QuestionText=@t, QType=@y, Points=@p WHERE Id=@id",
                    P("@t", q.QuestionText), P("@y", q.QType), P("@p", q.Points), P("@id", q.Id));
                Exec(c, t, "DELETE FROM Options WHERE QuestionId=@id", P("@id", q.Id));
            }

            if (q.QType == QuestionTypes.Mcq)
            {
                foreach (var o in q.Options)
                    Exec(c, t, "INSERT INTO Options(QuestionId, OptionText, IsCorrect) VALUES(@q, @t, @c)",
                        P("@q", id), P("@t", o.OptionText), P("@c", o.IsCorrect));
            }
        });
        return id;
    }

    public void Delete(int questionId) => Execute(@"
        SET XACT_ABORT ON;
        BEGIN TRAN;
        DELETE FROM Answers WHERE QuestionId=@id;
        DELETE FROM Options WHERE QuestionId=@id;
        DELETE FROM Questions WHERE Id=@id;
        COMMIT;", P("@id", questionId));
}
