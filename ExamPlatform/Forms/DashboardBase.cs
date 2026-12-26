using ExamPlatform.Helpers;
using ExamPlatform.Services;

namespace ExamPlatform.Forms;

/// <summary>Shared shell for the three dashboards: header, tab control, logout, inactivity timeout.</summary>
public partial class DashboardBase : Form
{
    /// <summary>True when the user chose "Log out" (or timed out): Program shows the login again.</summary>
    public bool LogoutRequested { get; private set; }

    public DashboardBase()
    {
        InitializeComponent();
        menuMain.Renderer = new ToolStripProfessionalRenderer(new ThemeColorTable()) { RoundedEdges = false };
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);

        var user = Session.CurrentUser;
        if (user == null) return; // design time

        lblWelcome.Text = $"{user.FullName}  ({user.Role})";
        InactivityService.Instance.TimedOut += OnIdleTimeout;
        InactivityService.Instance.Start(AppConfig.InactivityTimeoutMinutes);
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        InactivityService.Instance.TimedOut -= OnIdleTimeout;
        InactivityService.Instance.Stop();
        base.OnFormClosed(e);
    }

    private void OnIdleTimeout(object? sender, EventArgs e)
    {
        LogoutRequested = true;
        foreach (Form f in Application.OpenForms.Cast<Form>().Where(f => f != this).ToList())
            f.Close();
        Close();
    }

    // Flat, modern tab headers (the tab control is owner-drawn: DrawMode = OwnerDrawFixed in the Designer).
    private void tabMain_DrawItem(object? sender, DrawItemEventArgs e)
    {
        if (sender is not TabControl tab || e.Index < 0 || e.Index >= tab.TabPages.Count) return;

        bool selected = e.Index == tab.SelectedIndex;
        Rectangle r = e.Bounds;

        using (var back = new SolidBrush(selected ? Theme.Surface : Theme.Background))
            e.Graphics.FillRectangle(back, r);

        if (selected)
        {
            using (var accent = new SolidBrush(Theme.Primary))
                e.Graphics.FillRectangle(accent, r.X, r.Bottom - 3, r.Width, 3);
        }

        using (var f = new Font(tab.Font, selected ? FontStyle.Bold : FontStyle.Regular))
        {
            TextRenderer.DrawText(e.Graphics, tab.TabPages[e.Index].Text, f, r,
                selected ? Theme.Primary : Theme.Muted,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }
    }

    private void tabMain_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (Session.CurrentUser == null || tabMain.SelectedTab == null) return;
        foreach (Control c in tabMain.SelectedTab.Controls)
        {
            if (c is IRefreshable r) r.RefreshData();
        }
    }

    private void btnChangePassword_Click(object? sender, EventArgs e)
    {
        using var f = new ChangePasswordForm(Session.Current, forced: false);
        if (f.ShowDialog(this) == DialogResult.OK)
            UI.Info("Your password has been changed.");
    }

    // ---- About menu (shared by the Admin, Teacher and Student dashboards) ----
    private void mnuDeveloper_Click(object? sender, EventArgs e)
    {
        using var f = new DeveloperForm();
        f.ShowDialog(this);
    }

    private void mnuTechnology_Click(object? sender, EventArgs e)
    {
        using var f = new TechnologyForm();
        f.ShowDialog(this);
    }

    private void btnLogout_Click(object? sender, EventArgs e)
    {
        LogoutRequested = true;
        Close();
    }
}
