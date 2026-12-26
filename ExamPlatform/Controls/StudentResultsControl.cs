using System.Data;
using ExamPlatform.Data;
using ExamPlatform.Forms;
using ExamPlatform.Helpers;
using ExamPlatform.Models;
using ExamPlatform.Services;

namespace ExamPlatform.Controls;

public partial class StudentResultsControl : UserControl, IRefreshable
{
    private readonly ExamSessionRepository _repo = new();

    public StudentResultsControl()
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
        if (Session.CurrentUser == null) return;
        int? selected = UI.SelectedId(dgvResults, "SessionId");
        dgvResults.DataSource = _repo.GetStudentResults(Session.Current.Id);
        UI.SelectRow(dgvResults, "SessionId", selected);
    }

    private void btnReview_Click(object? sender, EventArgs e)
    {
        int? id = UI.SelectedId(dgvResults, "SessionId");
        if (id == null)
        {
            UI.Info("Select a result first.");
            return;
        }
        using var f = new ExamReviewForm(id.Value);
        f.ShowDialog(FindForm());
    }

    private void btnRefresh_Click(object? sender, EventArgs e) => RefreshData();
}
