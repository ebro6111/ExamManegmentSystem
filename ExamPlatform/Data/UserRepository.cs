using System.Data;
using System.Data.SqlClient;
using ExamPlatform.Models;
using static ExamPlatform.Data.DatabaseHelper;

namespace ExamPlatform.Data;

public class UserRepository
{
    private const string Cols = "Id, Username, PasswordHash, FullName, Email, Role, IsActive, MustChangePassword, CreatedAt";

    private static User Map(SqlDataReader r) => new()
    {
        Id = r.GetInt32(0),
        Username = r.GetString(1),
        PasswordHash = r.GetString(2),
        FullName = r.GetString(3),
        Email = r.IsDBNull(4) ? "" : r.GetString(4),
        Role = r.GetString(5),
        IsActive = r.GetBoolean(6),
        MustChangePassword = r.GetBoolean(7),
        CreatedAt = r.GetDateTime(8)
    };

    public User? GetById(int id) =>
        Query($"SELECT {Cols} FROM Users WHERE Id=@id", Map, P("@id", id)).FirstOrDefault();

    public User? GetByUsername(string username) =>
        Query($"SELECT {Cols} FROM Users WHERE Username=@u", Map, P("@u", username)).FirstOrDefault();

    public List<User> GetByRole(string role, bool activeOnly = true) =>
        Query($"SELECT {Cols} FROM Users WHERE Role=@r AND (@a=0 OR IsActive=1) ORDER BY FullName",
              Map, P("@r", role), P("@a", activeOnly ? 1 : 0));

    public DataTable GetTable() => Table(@"
        SELECT Id, Username, FullName, ISNULL(Email,'') AS Email, Role,
               CASE WHEN IsActive=1 THEN 'Yes' ELSE 'No' END AS Active,
               CreatedAt AS Created
        FROM Users ORDER BY Role, FullName");

    public bool UsernameExists(string username, int excludeId = 0) =>
        Convert.ToInt32(Scalar("SELECT COUNT(*) FROM Users WHERE Username=@u AND Id<>@id",
            P("@u", username), P("@id", excludeId))) > 0;

    public int Create(User u) => Convert.ToInt32(Scalar(@"
        INSERT INTO Users(Username, PasswordHash, FullName, Email, Role, IsActive, MustChangePassword)
        OUTPUT INSERTED.Id
        VALUES(@u, @h, @f, @e, @r, @a, @m)",
        P("@u", u.Username), P("@h", u.PasswordHash), P("@f", u.FullName), P("@e", u.Email),
        P("@r", u.Role), P("@a", u.IsActive), P("@m", u.MustChangePassword)));

    public void Update(User u) => Execute(
        "UPDATE Users SET FullName=@f, Email=@e, Role=@r, IsActive=@a WHERE Id=@id",
        P("@f", u.FullName), P("@e", u.Email), P("@r", u.Role), P("@a", u.IsActive), P("@id", u.Id));

    public void SetActive(int id, bool active) =>
        Execute("UPDATE Users SET IsActive=@a WHERE Id=@id", P("@a", active), P("@id", id));

    public void SetPassword(int id, string hash, bool mustChange) =>
        Execute("UPDATE Users SET PasswordHash=@h, MustChangePassword=@m WHERE Id=@id",
            P("@h", hash), P("@m", mustChange), P("@id", id));

    public void Delete(int id) => Execute(@"
        SET XACT_ABORT ON;
        BEGIN TRAN;
        UPDATE Courses SET TeacherId=NULL WHERE TeacherId=@id;
        DELETE FROM Answers WHERE SessionId IN (SELECT Id FROM ExamSessions WHERE StudentId=@id);
        DELETE FROM ExamSessions WHERE StudentId=@id;
        DELETE FROM Enrollments WHERE StudentId=@id;
        DELETE FROM Users WHERE Id=@id;
        COMMIT;", P("@id", id));
}
