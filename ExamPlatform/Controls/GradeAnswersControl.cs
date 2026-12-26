using System.Data;
using ExamPlatform.Data;
using ExamPlatform.Forms;
using ExamPlatform.Helpers;
using ExamPlatform.Models;
using ExamPlatform.Services;

namespace ExamPlatform.Controls;

public partial class GradeAnswersControl : UserControl, IRefreshable
{
    private readonly AnswerRepository _repo = new();

    public GradeAnswersControl()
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
        int? selected = UI.SelectedId(dgvPending, "AnswerId");
        var dt = _repo.GetPendingEssays(Session.TeacherFilter);
        dgvPending.DataSource = dt;
        lblPending.Text = $"{dt.Rows.Count} answer(s) waiting for grading";
        UI.SelectRow(dgvPending, "AnswerId", selected);
        ShowSelected();
    }

    private void ShowSelected()
    {
        var row = UI.SelectedRow(dgvPending);
        bool has = row != null;
        btnSaveGrade.Enabled = has;
        numPoints.Enabled = has;

        if (row == null)
        {
            txtQuestionView.Clear();
            txtAnswerView.Clear();
            lblMaxPoints.Text = "/ 0";
            return;
        }

        decimal max = Convert.ToDecimal(row["MaxPoints"]);
        txtQuestionView.Text = Convert.ToString(row["Question"]);
        txtAnswerView.Text = Convert.ToString(row["EssayText"]);
        numPoints.Maximum = max;
        numPoints.Value = 0;
        lblMaxPoints.Text = $"/ {max:0.##}";
    }

    private void dgvPending_SelectionChanged(object? sender, EventArgs e)
    {
        if (Session.CurrentUser == null) return;
        ShowSelected();
    }

    private void btnSaveGrade_Click(object? sender, EventArgs e)
    {
        int? id = UI.SelectedId(dgvPending, "AnswerId");
        if (id == null) return;

        try
        {
            _repo.Grade(id.Value, numPoints.Value);
            RefreshData();
        }
        catch (Exception ex)
        {
            UI.Error("Could not save the grade.\n\n" + ex.Message);
        }
    }

    private void btnRefresh_Click(object? sender, EventArgs e) => RefreshData();
}
