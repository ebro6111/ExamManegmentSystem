using System.Data;
using System.Globalization;
using System.Text;
using ExamPlatform.Data;
using ExamPlatform.Forms;
using ExamPlatform.Helpers;

namespace ExamPlatform.Controls;

public partial class ViewResultsControl : UserControl, IRefreshable
{
    private readonly ExamSessionRepository _repo = new();

    public ViewResultsControl()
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
        dgvResults.DataSource = _repo.GetResultsTable(Session.TeacherFilter);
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

    private void btnExport_Click(object? sender, EventArgs e)
    {
        if (dgvResults.DataSource is not DataTable dt || dt.Rows.Count == 0)
        {
            UI.Info("There are no results to export.");
            return;
        }

        sfdCsv.FileName = $"results-{DateTime.Now:yyyyMMdd-HHmm}.csv";
        if (sfdCsv.ShowDialog(FindForm()) != DialogResult.OK) return;

        var inv = CultureInfo.InvariantCulture;
        var sb = new StringBuilder();
        sb.AppendLine("Student,Course,Exam,Submitted,Score,Max,Status");
        foreach (DataRow r in dt.Rows)
        {
            string submitted = r["Submitted"] is DateTime d ? d.ToString("yyyy-MM-dd HH:mm", inv) : "";
            sb.AppendLine(string.Join(",",
                UI.CsvEscape(r["Student"]), UI.CsvEscape(r["Course"]), UI.CsvEscape(r["Exam"]),
                UI.CsvEscape(submitted),
                UI.CsvEscape(Convert.ToDecimal(r["Score"]).ToString("0.##", inv)),
                UI.CsvEscape(Convert.ToDecimal(r["MaxScore"]).ToString("0.##", inv)),
                UI.CsvEscape(r["Status"])));
        }

        try
        {
            File.WriteAllText(sfdCsv.FileName, sb.ToString(), new UTF8Encoding(true));
            UI.Info("Results exported:\n" + sfdCsv.FileName);
        }
        catch (Exception ex)
        {
            UI.Error("Could not write the file.\n\n" + ex.Message);
        }
    }

    private void btnRefresh_Click(object? sender, EventArgs e) => RefreshData();
}
