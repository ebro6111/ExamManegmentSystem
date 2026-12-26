using ExamPlatform.Data;
using ExamPlatform.Forms;
using ExamPlatform.Helpers;
using ExamPlatform.Models;

namespace ExamPlatform;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        try
        {
            DatabaseHelper.EnsureCreated();
        }
        catch (InvalidOperationException ex)
        {
            UI.Error(ex.Message);
            return;
        }
        catch (Exception ex)
        {
            UI.Error("Could not connect to or create the database.\n\n" + ex.Message +
                     "\n\nCheck the ExamDb connection string in App.config.");
            return;
        }

        while (true)
        {
            using var login = new LoginForm();
            if (login.ShowDialog() != DialogResult.OK || login.LoggedInUser == null)
                break;

            var user = login.LoggedInUser;

            if (user.MustChangePassword)
            {
                using var change = new ChangePasswordForm(user, forced: true);
                if (change.ShowDialog() != DialogResult.OK)
                    continue; // back to the login screen
                user = new UserRepository().GetById(user.Id) ?? user;
            }

            Session.CurrentUser = user;

            using DashboardBase dashboard = user.Role switch
            {
                Roles.Admin => new AdminDashboardForm(),
                Roles.Teacher => new TeacherDashboardForm(),
                _ => new StudentDashboardForm()
            };

            dashboard.ShowDialog();
            bool logout = dashboard.LogoutRequested;
            Session.CurrentUser = null;

            if (!logout) break;
        }
    }
}
