using System.Configuration;

namespace ExamPlatform.Helpers;

public static class AppConfig
{
    private const string DefaultConnection =
        @"Server=(localdb)\MSSQLLocalDB;Database=ExamPlatformDb2;Integrated Security=true;TrustServerCertificate=true;";

    public static string ConnectionString
    {
        get
        {
            string? cs = ConfigurationManager.ConnectionStrings["ExamDb"]?.ConnectionString;
            return string.IsNullOrWhiteSpace(cs) ? DefaultConnection : cs!;
        }
    }

    public static int InactivityTimeoutMinutes =>
        int.TryParse(ConfigurationManager.AppSettings["InactivityTimeoutMinutes"], out int m) ? m : 15;

    public static bool EnableLockdown =>
        !bool.TryParse(ConfigurationManager.AppSettings["EnableLockdown"], out bool b) || b;
}
