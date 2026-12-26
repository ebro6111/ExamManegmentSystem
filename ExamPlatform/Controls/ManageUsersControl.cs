using System.Data;
using ExamPlatform.Data;
using ExamPlatform.Forms;
using ExamPlatform.Helpers;
using ExamPlatform.Models;
using ExamPlatform.Services;

namespace ExamPlatform.Controls;

public partial class ManageUsersControl : UserControl, IRefreshable
{
    private readonly UserRepository _repo = new();

    public ManageUsersControl()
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
        if (Session.CurrentUser == null) return; // design time
        int? selected = UI.SelectedId(dgvUsers);
        dgvUsers.DataSource = _repo.GetTable();
        UI.SelectRow(dgvUsers, "Id", selected);
    }

    private User? SelectedUser()
    {
        int? id = UI.SelectedId(dgvUsers);
        if (id == null)
        {
            UI.Info("Select a user first.");
            return null;
        }
        return _repo.GetById(id.Value);
    }

    private void btnAdd_Click(object? sender, EventArgs e)
    {
        using var f = new UserEditorForm(null);
        if (f.ShowDialog(FindForm()) == DialogResult.OK) RefreshData();
    }

    private void btnEdit_Click(object? sender, EventArgs e)
    {
        var user = SelectedUser();
        if (user == null) return;
        using var f = new UserEditorForm(user);
        if (f.ShowDialog(FindForm()) == DialogResult.OK) RefreshData();
    }

    private void btnToggleActive_Click(object? sender, EventArgs e)
    {
        var user = SelectedUser();
        if (user == null) return;
        if (user.Id == Session.Current.Id)
        {
            UI.Warn("You cannot deactivate your own account.");
            return;
        }
        _repo.SetActive(user.Id, !user.IsActive);
        RefreshData();
    }

    private void btnResetPassword_Click(object? sender, EventArgs e)
    {
        var user = SelectedUser();
        if (user == null) return;
        if (!UI.Confirm($"Reset the password of '{user.Username}'?")) return;

        string temp = UI.RandomPassword();
        _repo.SetPassword(user.Id, AuthService.Hash(temp), mustChange: true);
        UI.Info($"Temporary password for '{user.Username}':\n\n{temp}\n\n" +
                "The user must choose a new password at the next login. This is shown only once.");
    }

    private void btnDelete_Click(object? sender, EventArgs e)
    {
        var user = SelectedUser();
        if (user == null) return;
        if (user.Id == Session.Current.Id)
        {
            UI.Warn("You cannot delete your own account.");
            return;
        }
        if (!UI.Confirm($"Delete '{user.Username}' permanently?\n\n" +
                        "Their enrollments and exam attempts are deleted too. (Deactivating keeps the data.)"))
            return;

        try
        {
            _repo.Delete(user.Id);
            RefreshData();
        }
        catch (Exception ex)
        {
            UI.Error("Could not delete the user.\n\n" + ex.Message);
        }
    }

    private void btnRefresh_Click(object? sender, EventArgs e) => RefreshData();
}
