using System.Data;
using System.Data.SqlClient;
using ExamPlatform.Models;
using static ExamPlatform.Data.DatabaseHelper;

namespace ExamPlatform.Data;

public class CourseRepository
{
    private const string Cols = "Id, Code, Name, Description, TeacherId, IsActive";

    private static Course Map(SqlDataReader r) => new()
    {
        Id = r.GetInt32(0),
        Code = r.GetString(1),
        Name = r.GetString(2),
        Description = r.IsDBNull(3) ? "" : r.GetString(3),
        TeacherId = r.IsDBNull(4) ? null : r.GetInt32(4),
        IsActive = r.GetBoolean(5)
    };

    public DataTable GetTable(int? teacherId) => Table(@"
        SELECT c.Id, c.Code, c.Name, ISNULL(u.FullName, '-') AS Teacher,
               (SELECT COUNT(*) FROM Enrollments e WHERE e.CourseId=c.Id) AS Students,
               CASE WHEN c.IsActive=1 THEN 'Yes' ELSE 'No' END AS Active
        FROM Courses c LEFT JOIN Users u ON u.Id=c.TeacherId
        WHERE (@t IS NULL OR c.TeacherId=@t)
        ORDER BY c.Code", PI("@t", teacherId));

    public List<Course> GetList(int? teacherId, bool activeOnly = true) =>
        Query($"SELECT {Cols} FROM Courses WHERE (@t IS NULL OR TeacherId=@t) AND (@a=0 OR IsActive=1) ORDER BY Code",
              Map, PI("@t", teacherId), P("@a", activeOnly ? 1 : 0));

    public Course? GetById(int id) =>
        Query($"SELECT {Cols} FROM Courses WHERE Id=@id", Map, P("@id", id)).FirstOrDefault();

    public bool CodeExists(string code, int excludeId = 0) =>
        Convert.ToInt32(Scalar("SELECT COUNT(*) FROM Courses WHERE Code=@c AND Id<>@id",
            P("@c", code), P("@id", excludeId))) > 0;

    public int Create(Course c) => Convert.ToInt32(Scalar(@"
        INSERT INTO Courses(Code, Name, Description, TeacherId, IsActive)
        OUTPUT INSERTED.Id VALUES(@c, @n, @d, @t, @a)",
        P("@c", c.Code), P("@n", c.Name), P("@d", c.Description), PI("@t", c.TeacherId), P("@a", c.IsActive)));

    public void Update(Course c) => Execute(
        "UPDATE Courses SET Code=@c, Name=@n, Description=@d, TeacherId=@t, IsActive=@a WHERE Id=@id",
        P("@c", c.Code), P("@n", c.Name), P("@d", c.Description), PI("@t", c.TeacherId),
        P("@a", c.IsActive), P("@id", c.Id));

    public void Delete(int id) => Execute(@"
        SET XACT_ABORT ON;
        BEGIN TRAN;
        DELETE FROM Answers WHERE SessionId IN
            (SELECT s.Id FROM ExamSessions s JOIN Exams e ON e.Id=s.ExamId WHERE e.CourseId=@id);
        DELETE FROM ExamSessions WHERE ExamId IN (SELECT Id FROM Exams WHERE CourseId=@id);
        DELETE FROM Options WHERE QuestionId IN
            (SELECT q.Id FROM Questions q JOIN Exams e ON e.Id=q.ExamId WHERE e.CourseId=@id);
        DELETE FROM Questions WHERE ExamId IN (SELECT Id FROM Exams WHERE CourseId=@id);
        DELETE FROM Exams WHERE CourseId=@id;
        DELETE FROM Enrollments WHERE CourseId=@id;
        DELETE FROM Courses WHERE Id=@id;
        COMMIT;", P("@id", id));

    public List<int> GetEnrolledStudentIds(int courseId) =>
        Query("SELECT StudentId FROM Enrollments WHERE CourseId=@c", r => r.GetInt32(0), P("@c", courseId));

    public void SetEnrollments(int courseId, IEnumerable<int> studentIds)
    {
        var ids = studentIds.Distinct().ToList();
        RunInTransaction((c, t) =>
        {
            Exec(c, t, "DELETE FROM Enrollments WHERE CourseId=@c", P("@c", courseId));
            foreach (int sid in ids)
                Exec(c, t, "INSERT INTO Enrollments(CourseId, StudentId) VALUES(@c, @s)",
                    P("@c", courseId), P("@s", sid));
        });
    }

    public List<Course> GetForStudent(int studentId) =>
        Query($"SELECT c.Id, c.Code, c.Name, c.Description, c.TeacherId, c.IsActive FROM Courses c " +
              "JOIN Enrollments e ON e.CourseId=c.Id WHERE e.StudentId=@s ORDER BY c.Code",
              Map, P("@s", studentId));
}
