using System.Data;
using System.Data.SqlClient;
using ExamPlatform.Helpers;
using ExamPlatform.Services;

namespace ExamPlatform.Data;

public static class DatabaseHelper
{
    public static SqlConnection OpenConnection()
    {
        var c = new SqlConnection(AppConfig.ConnectionString);
        c.Open();
        return c;
    }

    public static SqlParameter P(string name, object? value) =>
        new(name, value ?? DBNull.Value);

    public static SqlParameter PI(string name, int? value) =>
        new(name, SqlDbType.Int) { Value = value.HasValue ? (object)value.Value : DBNull.Value };

    public static int Execute(string sql, params SqlParameter[] ps)
    {
        using var c = OpenConnection();
        using var cmd = new SqlCommand(sql, c);
        cmd.Parameters.AddRange(ps);
        return cmd.ExecuteNonQuery();
    }

    public static object? Scalar(string sql, params SqlParameter[] ps)
    {
        using var c = OpenConnection();
        using var cmd = new SqlCommand(sql, c);
        cmd.Parameters.AddRange(ps);
        object? o = cmd.ExecuteScalar();
        return o == DBNull.Value ? null : o;
    }

    public static List<T> Query<T>(string sql, Func<SqlDataReader, T> map, params SqlParameter[] ps)
    {
        using var c = OpenConnection();
        using var cmd = new SqlCommand(sql, c);
        cmd.Parameters.AddRange(ps);
        using var r = cmd.ExecuteReader();
        var list = new List<T>();
        while (r.Read()) list.Add(map(r));
        return list;
    }

    public static DataTable Table(string sql, params SqlParameter[] ps)
    {
        using var c = OpenConnection();
        using var cmd = new SqlCommand(sql, c);
        cmd.Parameters.AddRange(ps);
        using var da = new SqlDataAdapter(cmd);
        var dt = new DataTable();
        da.Fill(dt);
        return dt;
    }

    public static void RunInTransaction(Action<SqlConnection, SqlTransaction> work)
    {
        using var c = OpenConnection();
        using var t = c.BeginTransaction();
        try
        {
            work(c, t);
            t.Commit();
        }
        catch
        {
            t.Rollback();
            throw;
        }
    }

    public static int Exec(SqlConnection c, SqlTransaction t, string sql, params SqlParameter[] ps)
    {
        using var cmd = new SqlCommand(sql, c, t);
        cmd.Parameters.AddRange(ps);
        return cmd.ExecuteNonQuery();
    }

    public static object? ExecScalar(SqlConnection c, SqlTransaction t, string sql, params SqlParameter[] ps)
    {
        using var cmd = new SqlCommand(sql, c, t);
        cmd.Parameters.AddRange(ps);
        object? o = cmd.ExecuteScalar();
        return o == DBNull.Value ? null : o;
    }

    // ------------------------------------------------------------------
    //  Database + schema creation (runs on every start, idempotent)
    // ------------------------------------------------------------------
    private static readonly string[] SchemaStatements =
    {
        @"IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
          CREATE TABLE dbo.Users(
            Id INT IDENTITY(1,1) PRIMARY KEY,
            Username NVARCHAR(50) NOT NULL UNIQUE,
            PasswordHash NVARCHAR(100) NOT NULL,
            FullName NVARCHAR(100) NOT NULL,
            Email NVARCHAR(150) NULL,
            Role NVARCHAR(20) NOT NULL,
            IsActive BIT NOT NULL DEFAULT 1,
            MustChangePassword BIT NOT NULL DEFAULT 0,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME());",

        @"IF OBJECT_ID(N'dbo.Courses', N'U') IS NULL
          CREATE TABLE dbo.Courses(
            Id INT IDENTITY(1,1) PRIMARY KEY,
            Code NVARCHAR(20) NOT NULL UNIQUE,
            Name NVARCHAR(150) NOT NULL,
            Description NVARCHAR(500) NULL,
            TeacherId INT NULL REFERENCES dbo.Users(Id),
            IsActive BIT NOT NULL DEFAULT 1);",

        @"IF OBJECT_ID(N'dbo.Enrollments', N'U') IS NULL
          CREATE TABLE dbo.Enrollments(
            CourseId INT NOT NULL REFERENCES dbo.Courses(Id),
            StudentId INT NOT NULL REFERENCES dbo.Users(Id),
            EnrolledAt DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
            PRIMARY KEY (CourseId, StudentId));",

        @"IF OBJECT_ID(N'dbo.Exams', N'U') IS NULL
          CREATE TABLE dbo.Exams(
            Id INT IDENTITY(1,1) PRIMARY KEY,
            CourseId INT NOT NULL REFERENCES dbo.Courses(Id),
            Title NVARCHAR(150) NOT NULL,
            Description NVARCHAR(500) NULL,
            DurationMinutes INT NOT NULL,
            IsPublished BIT NOT NULL DEFAULT 0,
            CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME());",

        @"IF OBJECT_ID(N'dbo.Questions', N'U') IS NULL
          CREATE TABLE dbo.Questions(
            Id INT IDENTITY(1,1) PRIMARY KEY,
            ExamId INT NOT NULL REFERENCES dbo.Exams(Id),
            QuestionText NVARCHAR(MAX) NOT NULL,
            QType NVARCHAR(10) NOT NULL,
            Points DECIMAL(6,2) NOT NULL,
            OrderNo INT NOT NULL);",

        @"IF OBJECT_ID(N'dbo.Options', N'U') IS NULL
          CREATE TABLE dbo.Options(
            Id INT IDENTITY(1,1) PRIMARY KEY,
            QuestionId INT NOT NULL REFERENCES dbo.Questions(Id),
            OptionText NVARCHAR(500) NOT NULL,
            IsCorrect BIT NOT NULL DEFAULT 0);",

        @"IF OBJECT_ID(N'dbo.ExamSessions', N'U') IS NULL
          CREATE TABLE dbo.ExamSessions(
            Id INT IDENTITY(1,1) PRIMARY KEY,
            ExamId INT NOT NULL REFERENCES dbo.Exams(Id),
            StudentId INT NOT NULL REFERENCES dbo.Users(Id),
            StartedAt DATETIME2 NOT NULL,
            SubmittedAt DATETIME2 NULL,
            Status NVARCHAR(15) NOT NULL,
            Score DECIMAL(8,2) NOT NULL DEFAULT 0,
            CONSTRAINT UQ_ExamSessions_ExamStudent UNIQUE (ExamId, StudentId));",

        @"IF OBJECT_ID(N'dbo.Answers', N'U') IS NULL
          CREATE TABLE dbo.Answers(
            Id INT IDENTITY(1,1) PRIMARY KEY,
            SessionId INT NOT NULL REFERENCES dbo.ExamSessions(Id),
            QuestionId INT NOT NULL REFERENCES dbo.Questions(Id),
            SelectedOptionId INT NULL,
            EssayText NVARCHAR(MAX) NULL,
            PointsAwarded DECIMAL(6,2) NULL,
            IsGraded BIT NOT NULL DEFAULT 0,
            CONSTRAINT UQ_Answers_SessionQuestion UNIQUE (SessionId, QuestionId));"
    };

    private static readonly Dictionary<string, string[]> ExpectedColumns = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Users"] = new[] { "Id", "Username", "PasswordHash", "FullName", "Email", "Role", "IsActive", "MustChangePassword", "CreatedAt" },
        ["Courses"] = new[] { "Id", "Code", "Name", "Description", "TeacherId", "IsActive" },
        ["Enrollments"] = new[] { "CourseId", "StudentId", "EnrolledAt" },
        ["Exams"] = new[] { "Id", "CourseId", "Title", "Description", "DurationMinutes", "IsPublished", "CreatedAt" },
        ["Questions"] = new[] { "Id", "ExamId", "QuestionText", "QType", "Points", "OrderNo" },
        ["Options"] = new[] { "Id", "QuestionId", "OptionText", "IsCorrect" },
        ["ExamSessions"] = new[] { "Id", "ExamId", "StudentId", "StartedAt", "SubmittedAt", "Status", "Score" },
        ["Answers"] = new[] { "Id", "SessionId", "QuestionId", "SelectedOptionId", "EssayText", "PointsAwarded", "IsGraded" },
    };

    /// <summary>Returns one line per table whose columns differ from what the application needs.</summary>
    public static List<string> FindSchemaProblems(Dictionary<string, HashSet<string>> actual)
    {
        var problems = new List<string>();
        foreach (var table in ExpectedColumns)
        {
            if (!actual.TryGetValue(table.Key, out var have))
            {
                problems.Add($"{table.Key}: table is missing");
                continue;
            }
            var missing = table.Value.Where(c => !have.Contains(c)).ToList();
            if (missing.Count > 0)
                problems.Add($"{table.Key}: missing column(s) {string.Join(", ", missing)}");
        }
        return problems;
    }

    private static void VerifySchema(string dbName)
    {
        var actual = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);
        foreach (var (table, column) in Query(
            "SELECT TABLE_NAME, COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'dbo'",
            r => (r.GetString(0), r.GetString(1))))
        {
            if (!actual.TryGetValue(table, out var set))
                actual[table] = set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            set.Add(column);
        }

        var problems = FindSchemaProblems(actual);
        if (problems.Count == 0) return;

        throw new InvalidOperationException(
            $"The database '{dbName}' already contains tables from a different version of this application:\n\n" +
            string.Join("\n", problems.Select(p => " - " + p)) +
            "\n\nHow to fix it:\n" +
            " 1) Change  Database=" + dbName + "  in App.config to a new name (for example " + dbName + "2), or\n" +
            " 2) Delete the old database in Visual Studio (View > SQL Server Object Explorer > " +
            "(localdb)\\MSSQLLocalDB > Databases > " + dbName + " > right-click > Delete) and start again.\n\n" +
            "The new database and all tables are then created automatically.");
    }

    public static void EnsureCreated()
    {
        var builder = new SqlConnectionStringBuilder(AppConfig.ConnectionString);
        string dbName = builder.InitialCatalog;
        if (string.IsNullOrWhiteSpace(dbName)) dbName = "ExamPlatformDb";

        // 1. Create the database if needed (connect to master).
        var master = new SqlConnectionStringBuilder(AppConfig.ConnectionString) { InitialCatalog = "master" };
        using (var c = new SqlConnection(master.ConnectionString))
        {
            c.Open();
            string safe = dbName.Replace("]", "]]");
            using var cmd = new SqlCommand(
                $"IF DB_ID(@n) IS NULL EXEC(N'CREATE DATABASE [{safe}]')", c);
            cmd.Parameters.AddWithValue("@n", dbName);
            cmd.ExecuteNonQuery();
        }

        // 2. Create tables.
        using (var c = OpenConnection())
        {
            foreach (string sql in SchemaStatements)
            {
                using var cmd = new SqlCommand(sql, c);
                cmd.ExecuteNonQuery();
            }
        }

        // 2b. A database from another version of the app may already hold tables with the same names.
        //     CREATE TABLE was skipped for those, so verify the columns we rely on actually exist.
        VerifySchema(dbName);

        // 3. Seed the first admin (forced to change the password at first login).
        object? count = Scalar("SELECT COUNT(*) FROM Users");
        if (Convert.ToInt32(count) == 0)
        {
            Execute(@"INSERT INTO Users(Username, PasswordHash, FullName, Email, Role, IsActive, MustChangePassword)
                      VALUES(@u, @h, @f, @e, @r, 1, 1)",
                P("@u", "admin"),
                P("@h", AuthService.Hash("Admin@123")),
                P("@f", "Administrator"),
                P("@e", ""),
                P("@r", Models.Roles.Admin));
        }
    }
}
