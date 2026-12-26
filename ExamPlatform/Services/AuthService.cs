using ExamPlatform.Data;
using ExamPlatform.Models;

namespace ExamPlatform.Services;

public class AuthService
{
    private const int WorkFactor = 11;
    private readonly UserRepository _users = new();

    public static string Hash(string password) =>
        BCrypt.Net.BCrypt.HashPassword(password, WorkFactor);

    public static bool Verify(string password, string hash)
    {
        try { return BCrypt.Net.BCrypt.Verify(password, hash); }
        catch { return false; }
    }

    /// <summary>Policy: 8+ characters with letters and digits. Returns an error message or null.</summary>
    public static string? ValidatePolicy(string password)
    {
        if (password.Length < 8) return "The password must be at least 8 characters long.";
        if (!password.Any(char.IsLetter)) return "The password must contain at least one letter.";
        if (!password.Any(char.IsDigit)) return "The password must contain at least one digit.";
        return null;
    }

    /// <summary>Returns the user when the credentials are valid and the account is active.</summary>
    public User? Login(string username, string password)
    {
        var user = _users.GetByUsername(username.Trim());
        if (user == null || !user.IsActive) return null;
        return Verify(password, user.PasswordHash) ? user : null;
    }
}
