using ExamPlatform.Data;
using ExamPlatform.Helpers;
using ExamPlatform.Models;

namespace ExamPlatform.Forms;

public partial class ManageQuestionsForm : Form
{
    private readonly QuestionRepository _repo = new();
    private Exam? _exam;
    private List<Question> _questions = new();
    private Question? _current;
    private bool _locked;
    private bool _loading;

    public ManageQuestionsForm()
    {
        InitializeComponent();
    }

    public ManageQuestionsForm(Exam exam) : this()
    {
        _exam = exam;
        Text = $"Questions - {exam.Title}";
        lblExamTitle.Text = exam.Title;
        cboType.SelectedIndex = 0;

        _locked = new ExamSessionRepository().HasSessions(exam.Id);
        if (_locked)
        {
            lblLocked.Text = "This exam already has attempts: questions are read-only.";
            SetEditable(false);
        }

        LoadQuestions();
    }

    private void SetEditable(bool editable)
    {
        txtQuestionText.ReadOnly = !editable;
        cboType.Enabled = editable;
        numPoints.Enabled = editable;
        dgvOptions.Enabled = editable;
        btnSave.Enabled = editable;
        btnNew.Enabled = editable;
        btnDeleteQuestion.Enabled = editable;
    }

    private void LoadQuestions(int? selectId = null)
    {
        if (_exam == null) return;
        _questions = _repo.GetByExam(_exam.Id);
        dgvQuestions.DataSource = _repo.GetTable(_exam.Id);

        if (dgvQuestions.Rows.Count == 0)
        {
            ShowQuestion(null);
            return;
        }
        if (selectId != null) UI.SelectRow(dgvQuestions, "Id", selectId);
        ShowSelected();
    }

    private void ShowSelected()
    {
        int? id = UI.SelectedId(dgvQuestions);
        if (id == null) return;
        ShowQuestion(_questions.FirstOrDefault(q => q.Id == id.Value));
    }

    private void ShowQuestion(Question? q)
    {
        _loading = true;
        try
        {
            _current = q;
            txtQuestionText.Text = q?.QuestionText ?? "";
            cboType.SelectedItem = q?.QType ?? QuestionTypes.Mcq;
            numPoints.Value = Math.Max(numPoints.Minimum, Math.Min(numPoints.Maximum, q?.Points ?? 1));

            dgvOptions.Rows.Clear();
            if (q != null && q.QType == QuestionTypes.Mcq)
            {
                foreach (var o in q.Options)
                    dgvOptions.Rows.Add(o.OptionText, o.IsCorrect);
            }
            UpdateOptionsEnabled();
        }
        finally
        {
            _loading = false;
        }
    }

    private void UpdateOptionsEnabled()
    {
        bool mcq = cboType.SelectedItem as string == QuestionTypes.Mcq;
        dgvOptions.Enabled = mcq && !_locked;
        lblOptions.Enabled = mcq;
    }

    private void dgvQuestions_SelectionChanged(object? sender, EventArgs e)
    {
        if (_exam == null) return;
        ShowSelected();
    }

    private void cboType_SelectedIndexChanged(object? sender, EventArgs e) => UpdateOptionsEnabled();

    private void btnNew_Click(object? sender, EventArgs e)
    {
        dgvQuestions.CurrentCell = null;
        dgvQuestions.ClearSelection();
        ShowQuestion(null);
        txtQuestionText.Focus();
    }

    private void dgvOptions_CurrentCellDirtyStateChanged(object? sender, EventArgs e)
    {
        if (dgvOptions.IsCurrentCellDirty)
            dgvOptions.CommitEdit(DataGridViewDataErrorContexts.Commit);
    }

    // Single-choice: ticking one option clears the others.
    private void dgvOptions_CellValueChanged(object? sender, DataGridViewCellEventArgs e)
    {
        if (_loading || e.ColumnIndex != 1 || e.RowIndex < 0) return;
        if (!Convert.ToBoolean(dgvOptions.Rows[e.RowIndex].Cells[1].Value ?? false)) return;

        _loading = true;
        try
        {
            foreach (DataGridViewRow row in dgvOptions.Rows)
            {
                if (row.Index != e.RowIndex && !row.IsNewRow)
                    row.Cells[1].Value = false;
            }
        }
        finally
        {
            _loading = false;
        }
    }

    private void btnSave_Click(object? sender, EventArgs e)
    {
        if (_exam == null || _locked) return;

        string text = txtQuestionText.Text.Trim();
        if (text.Length == 0)
        {
            UI.Warn("Enter the question text.");
            txtQuestionText.Focus();
            return;
        }

        string type = cboType.SelectedItem as string ?? QuestionTypes.Mcq;
        var q = new Question
        {
            Id = _current?.Id ?? 0,
            ExamId = _exam.Id,
            QuestionText = text,
            QType = type,
            Points = numPoints.Value
        };

        if (type == QuestionTypes.Mcq)
        {
            foreach (DataGridViewRow row in dgvOptions.Rows)
            {
                if (row.IsNewRow) continue;
                string optText = (row.Cells[0].Value as string)?.Trim() ?? "";
                if (optText.Length == 0) continue;
                q.Options.Add(new Option
                {
                    OptionText = optText,
                    IsCorrect = Convert.ToBoolean(row.Cells[1].Value ?? false)
                });
            }

            if (q.Options.Count < 2)
            {
                UI.Warn("A multiple-choice question needs at least two options.");
                return;
            }
            if (q.Options.Count(o => o.IsCorrect) != 1)
            {
                UI.Warn("Tick exactly one correct option.");
                return;
            }
        }

        try
        {
            int id = _repo.Save(q);
            LoadQuestions(id);
        }
        catch (Exception ex)
        {
            UI.Error("Could not save the question.\n\n" + ex.Message);
        }
    }

    private void btnDeleteQuestion_Click(object? sender, EventArgs e)
    {
        int? id = UI.SelectedId(dgvQuestions);
        if (id == null || _locked) return;
        if (!UI.Confirm("Delete the selected question?")) return;

        try
        {
            _repo.Delete(id.Value);
            LoadQuestions();
        }
        catch (Exception ex)
        {
            UI.Error("Could not delete the question.\n\n" + ex.Message);
        }
    }
}
