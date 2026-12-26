using ExamPlatform.Data;
using ExamPlatform.Helpers;
using ExamPlatform.Models;
using ExamPlatform.Services;

namespace ExamPlatform.Forms;

public partial class ChangePasswordForm : DialogBase
{
    private readonly UserRepository _users = new();
    private User? _user;

    public ChangePasswordForm()
    {
        InitializeComponent();
    }

    public ChangePasswordForm(User user, bool forced) : this()
    {
        _user = user;
        if (forced)
        {
            Text = "Choose a new password";
            lblPolicy.Text = "First login: you must choose a new password (8+ characters, letters and digits).";
            lblPolicy.MaximumSize = new Size(316, 0);
        }
    }

    protected override bool OnSave()
    {
        if (_user == null) return false;

        var fresh = _users.GetById(_user.Id);
        if (fresh == null || !AuthService.Verify(txtCurrent.Text, fresh.PasswordHash))
        {
            UI.Warn("The current password is incorrect.");
            txtCurrent.Focus();
            return false;
        }

        string? error = AuthService.ValidatePolicy(txtNew.Text);
        if (error != null)
        {
            UI.Warn(error);
            txtNew.Focus();
            return false;
        }

        if (txtNew.Text != txtConfirm.Text)
        {
            UI.Warn("The new password and its confirmation do not match.");
            txtConfirm.Focus();
            return false;
        }

        if (txtNew.Text == txtCurrent.Text)
        {
            UI.Warn("The new password must be different from the current one.");
            txtNew.Focus();
            return false;
        }

        _users.SetPassword(_user.Id, AuthService.Hash(txtNew.Text), mustChange: false);
        return true;
    }
}
