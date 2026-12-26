using ExamPlatform.Models;

namespace ExamPlatform.Helpers;

/// <summary>Holds the logged-in user for the lifetime of a dashboard.</summary>
public static class Session
{
    public static User? CurrentUser { get; set; }

    public static User Current =>
        CurrentUser ?? throw new InvalidOperationException("No user is logged in.");

    /// <summary>For teachers: their id (to filter data to own courses). For admins: null (everything).</summary>
    public static int? TeacherFilter =>
        CurrentUser?.Role == Roles.Teacher ? CurrentUser.Id : null;
}
