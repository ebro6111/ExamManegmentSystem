using ExamPlatform.Models;
using ExamPlatform.Services;

namespace ExamPlatform.Forms;

public partial class LoginForm : Form
{
    private const int MaxAttempts = 5;
    private const int LockSeconds = 30;

    // Static so the lockout survives logout / login cycles within one run.
    private static int _failedAttempts;
    private static DateTime _lockedUntil = DateTime.MinValue;

    /// <summary>Set after a successful login; read by Program.cs.</summary>
    public User? LoggedInUser { get; private set; }

    public LoginForm()
    {
        InitializeComponent();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (DateTime.Now < _lockedUntil) ApplyLockout();
    }

    private void btnLogin_Click(object? sender, EventArgs e)
    {
        lblMessage.Text = string.Empty;

        if (DateTime.Now < _lockedUntil)
        {
            ApplyLockout();
            return;
        }

        string username = txtUsername.Text.Trim();
        string password = txtPassword.Text;

        if (username.Length == 0 || password.Length == 0)
        {
            lblMessage.Text = "Enter your username and password.";
            return;
        }

        User? user;
        try
        {
            user = new AuthService().Login(username, password);
        }
        catch (Exception ex)
        {
            lblMessage.Text = "Database error: " + ex.Message;
            return;
        }

        if (user == null)
        {
            _failedAttempts++;
            txtPassword.Clear();
            txtPassword.Focus();

            if (_failedAttempts >= MaxAttempts)
            {
                _failedAttempts = 0;
                _lockedUntil = DateTime.Now.AddSeconds(LockSeconds);
                ApplyLockout();
            }
            else
            {
                lblMessage.Text = $"Invalid credentials. Attempts left: {MaxAttempts - _failedAttempts}.";
            }
            return;
        }

        _failedAttempts = 0;
        LoggedInUser = user;
        DialogResult = DialogResult.OK;
        Close();
    }

    private void ApplyLockout()
    {
        SetInputsEnabled(false);
        UpdateLockoutMessage();
        tmrLockout.Start();
    }

    private void UpdateLockoutMessage()
    {
        int left = (int)Math.Ceiling((_lockedUntil - DateTime.Now).TotalSeconds);
        lblMessage.Text = $"Too many failed attempts. Try again in {Math.Max(left, 0)} s.";
    }

    private void tmrLockout_Tick(object? sender, EventArgs e)
    {
        if (DateTime.Now >= _lockedUntil)
        {
            tmrLockout.Stop();
            SetInputsEnabled(true);
            lblMessage.Text = string.Empty;
            txtUsername.Focus();
            return;
        }
        UpdateLockoutMessage();
    }

    private void SetInputsEnabled(bool enabled)
    {
        txtUsername.Enabled = enabled;
        txtPassword.Enabled = enabled;
        btnLogin.Enabled = enabled;
        chkShowPassword.Enabled = enabled;
    }

    private void chkShowPassword_CheckedChanged(object? sender, EventArgs e)
    {
        txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
    }
}
