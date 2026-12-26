using ExamPlatform.Data;

namespace ExamPlatform.Forms;

/// <summary>Per-question review of a submitted exam (used by students and teachers).</summary>
public partial class ExamReviewForm : Form
{
    public ExamReviewForm()
    {
        InitializeComponent();
    }

    public ExamReviewForm(int sessionId) : this()
    {
        dgvReview.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
        dgvReview.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

        var summary = new ExamSessionRepository().GetSummary(sessionId);
        if (summary.Rows.Count > 0)
        {
            var r = summary.Rows[0];
            decimal score = Convert.ToDecimal(r["Score"]);
            decimal max = Convert.ToDecimal(r["MaxScore"]);
            lblSummary.Text = $"{r["Student"]}  -  {r["Exam"]} ({r["Course"]})\n" +
                              $"Score: {score:0.##} / {max:0.##}     Status: {r["Status"]}";
            Text = $"Review - {r["Exam"]}";
        }

        dgvReview.DataSource = new AnswerRepository().GetReview(sessionId);
    }
}
