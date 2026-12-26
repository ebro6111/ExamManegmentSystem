using System.Text.RegularExpressions;
using ExamPlatform.Data;
using ExamPlatform.Helpers;
using ExamPlatform.Models;
using ExamPlatform.Services;

namespace ExamPlatform.Forms;

public partial class UserEditorForm : DialogBase
{
    private readonly UserRepository _repo = new();
    private User? _editing;

    public UserEditorForm()
    {
        InitializeComponent();
    }

    public UserEditorForm(User? user) : this()
    {
        _editing = user;
        cboRole.SelectedIndex = 2; // Student

        if (user == null)
        {
            Text = "Add user";
            return;
        }

        Text = "Edit user";
        txtUsername.Text = user.Username;
        txtUsername.ReadOnly = true;
        txtFullName.Text = user.FullName;
        txtEmail.Text = user.Email;
        cboRole.SelectedItem = user.Role;
        chkActive.Checked = user.IsActive;
        lblPassword.Visible = false;
        txtPassword.Visible = false;

        // Never let an admin lock themselves out.
        if (Session.CurrentUser?.Id == user.Id)
        {
            cboRole.Enabled = false;
            chkActive.Enabled = false;
        }
    }

    protected override bool OnSave()
    {
        string username = txtUsername.Text.Trim();
        string fullName = txtFullName.Text.Trim();
        string email = txtEmail.Text.Trim();

        if (_editing == null)
        {
            if (!Regex.IsMatch(username, @"^[A-Za-z0-9._-]{3,50}$"))
            {
                UI.Warn("Username: 3-50 characters (letters, digits, '.', '_' or '-').");
                txtUsername.Focus();
                return false;
            }
            if (_repo.UsernameExists(username))
            {
                UI.Warn("This username is already taken.");
                txtUsername.Focus();
                return false;
            }
        }

        if (fullName.Length == 0)
        {
            UI.Warn("Enter the full name.");
            txtFullName.Focus();
            return false;
        }

        if (email.Length > 0 && !Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
        {
            UI.Warn("The email address is not valid.");
            txtEmail.Focus();
            return false;
        }

        if (cboRole.SelectedItem is not string role)
        {
            UI.Warn("Select a role.");
            return false;
        }

        if (_editing == null)
        {
            string? error = AuthService.ValidatePolicy(txtPassword.Text);
            if (error != null)
            {
                UI.Warn(error);
                txtPassword.Focus();
                return false;
            }

            _repo.Create(new User
            {
                Username = username,
                FullName = fullName,
                Email = email,
                Role = role,
                IsActive = chkActive.Checked,
                PasswordHash = AuthService.Hash(txtPassword.Text),
                MustChangePassword = true // forced change at first login
            });
        }
        else
        {
            _editing.FullName = fullName;
            _editing.Email = email;
            _editing.Role = role;
            _editing.IsActive = chkActive.Checked;
            _repo.Update(_editing);
        }
        return true;
    }
}
