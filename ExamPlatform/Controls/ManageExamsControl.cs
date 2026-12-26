using System.Data;
using ExamPlatform.Data;
using ExamPlatform.Forms;
using ExamPlatform.Helpers;
using ExamPlatform.Models;
using ExamPlatform.Services;

namespace ExamPlatform.Controls;

public partial class ManageExamsControl : UserControl, IRefreshable
{
    private readonly ExamRepository _repo = new();

    public ManageExamsControl()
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
        int? selected = UI.SelectedId(dgvExams);
        dgvExams.DataSource = _repo.GetTable(Session.TeacherFilter);
        UI.SelectRow(dgvExams, "Id", selected);
    }

    private Exam? SelectedExam()
    {
        int? id = UI.SelectedId(dgvExams);
        if (id == null)
        {
            UI.Info("Select an exam first.");
            return null;
        }
        return _repo.GetById(id.Value);
    }

    private void btnAdd_Click(object? sender, EventArgs e)
    {
        using var f = new ExamEditorForm(null);
        if (f.ShowDialog(FindForm()) == DialogResult.OK) RefreshData();
    }

    private void btnEdit_Click(object? sender, EventArgs e)
    {
        var exam = SelectedExam();
        if (exam == null) return;
        using var f = new ExamEditorForm(exam);
        if (f.ShowDialog(FindForm()) == DialogResult.OK) RefreshData();
    }

    private void btnQuestions_Click(object? sender, EventArgs e)
    {
        var exam = SelectedExam();
        if (exam == null) return;
        using var f = new ManageQuestionsForm(exam);
        f.ShowDialog(FindForm());
        RefreshData();
    }

    private void btnPublish_Click(object? sender, EventArgs e)
    {
        var exam = SelectedExam();
        if (exam == null) return;

        if (!exam.IsPublished)
        {
            int questions = Convert.ToInt32(UI.SelectedRow(dgvExams)?["Questions"] ?? 0);
            if (questions == 0)
            {
                UI.Warn("Add at least one question before publishing the exam.");
                return;
            }
            if (!UI.Confirm($"Publish '{exam.Title}'? Enrolled students will see it immediately."))
                return;
        }

        _repo.SetPublished(exam.Id, !exam.IsPublished);
        RefreshData();
    }

    private void btnDelete_Click(object? sender, EventArgs e)
    {
        var exam = SelectedExam();
        if (exam == null) return;
        if (!UI.Confirm($"Delete exam '{exam.Title}' permanently?\n\n" +
                        "Its questions and all student attempts and results are deleted too."))
            return;

        try
        {
            _repo.Delete(exam.Id);
            RefreshData();
        }
        catch (Exception ex)
        {
            UI.Error("Could not delete the exam.\n\n" + ex.Message);
        }
    }

    private void btnRefresh_Click(object? sender, EventArgs e) => RefreshData();
}
