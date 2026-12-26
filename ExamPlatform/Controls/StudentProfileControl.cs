using System.Data;
using ExamPlatform.Data;
using ExamPlatform.Forms;
using ExamPlatform.Helpers;
using ExamPlatform.Models;
using ExamPlatform.Services;

namespace ExamPlatform.Controls;

public partial class StudentProfileControl : UserControl, IRefreshable
{
    public StudentProfileControl()
    {
        InitializeComponent();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        RefreshData();
    }

    public void RefreshData()
    {
        var user = Session.CurrentUser;
        if (user == null) return;

        lblNameValue.Text = user.FullName;
        lblUserValue.Text = user.Username;
        lblEmailValue.Text = string.IsNullOrWhiteSpace(user.Email) ? "-" : user.Email;
        lblRoleValue.Text = user.Role;

        var courses = new CourseRepository().GetForStudent(user.Id);
        lblCoursesValue.Text = courses.Count == 0
            ? "(not enrolled in any course)"
            : string.Join(Environment.NewLine, courses.Select(c => c.ToString()));
    }

    private void btnChangePassword_Click(object? sender, EventArgs e)
    {
        using var f = new ChangePasswordForm(Session.Current, forced: false);
        if (f.ShowDialog(FindForm()) == DialogResult.OK)
            UI.Info("Your password has been changed.");
    }
}
