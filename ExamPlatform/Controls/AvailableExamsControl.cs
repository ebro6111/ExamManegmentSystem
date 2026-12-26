using System.Data;
using ExamPlatform.Data;
using ExamPlatform.Forms;
using ExamPlatform.Helpers;
using ExamPlatform.Models;
using ExamPlatform.Services;

namespace ExamPlatform.Controls;

public partial class AvailableExamsControl : UserControl, IRefreshable
{
    private readonly ExamRepository _exams = new();
    private readonly ExamSessionRepository _sessions = new();

    public AvailableExamsControl()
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
        int? selected = UI.SelectedId(dgvExams, "ExamId");
        dgvExams.DataSource = _exams.GetAvailableForStudent(Session.Current.Id);
        UI.SelectRow(dgvExams, "ExamId", selected);
    }

    private void btnStart_Click(object? sender, EventArgs e)
    {
        var row = UI.SelectedRow(dgvExams);
        if (row == null)
        {
            UI.Info("Select an exam first.");
            return;
        }

        int examId = Convert.ToInt32(row["ExamId"]);
        bool resuming = Convert.ToString(row["Status"]) == "In progress";
        string title = Convert.ToString(row["Exam"]) ?? "";
        int minutes = Convert.ToInt32(row["Duration"]);

        string prompt = resuming
            ? $"Resume '{title}'?\n\nThe timer has kept running since you started."
            : $"Start '{title}'?\n\nYou will have {minutes} minutes. The timer cannot be paused and you have only one attempt.";
        if (!UI.Confirm(prompt)) return;

        try
        {
            var session = _sessions.StartOrResume(examId, Session.Current.Id, out string? error);
            if (session == null)
            {
                UI.Warn(error ?? "This exam cannot be started.");
                RefreshData();
                return;
            }

            var exam = _exams.GetById(examId)!;
            var questions = new QuestionRepository().GetByExam(examId);

            using var f = new ExamForm(exam, session, questions);
            f.ShowDialog(FindForm());
        }
        catch (Exception ex)
        {
            UI.Error("Could not start the exam.\n\n" + ex.Message);
        }
        RefreshData();
    }

    private void btnRefresh_Click(object? sender, EventArgs e) => RefreshData();
}
