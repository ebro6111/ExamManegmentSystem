using ExamPlatform.Data;
using ExamPlatform.Helpers;
using ExamPlatform.Models;
using ExamPlatform.Services;

namespace ExamPlatform.Forms;

/// <summary>
/// The exam-taking screen: countdown timer, auto-save, resume, optional full-screen lockdown.
/// Answers are kept in memory and written to the database on navigation, every 30 s, and on submit.
/// </summary>
public partial class ExamForm : Form
{
    private Exam _exam = new();
    private ExamSession _session = new();
    private List<Question> _questions = new();

    private readonly AnswerRepository _answers = new();
    private readonly ExamSessionRepository _sessions = new();
    private readonly Dictionary<int, int> _selected = new();     // questionId -> optionId
    private readonly Dictionary<int, string> _essays = new();    // questionId -> text
    private readonly HashSet<int> _dirty = new();                // questions with unsaved changes
    private readonly List<Button> _navButtons = new();

    private int _index = -1;
    private DateTime _endsAt;
    private bool _allowClose;
    private bool _finishing;
    private bool _saveWarningShown;

    public ExamForm()
    {
        InitializeComponent();
    }

    public ExamForm(Exam exam, ExamSession session, List<Question> questions) : this()
    {
        _exam = exam;
        _session = session;
        _questions = questions;
    }

    // ------------------------------------------------------------------ lifecycle
    private void ExamForm_Load(object? sender, EventArgs e)
    {
        if (_questions.Count == 0) return; // design time

        lblExamTitle.Text = _exam.Title;
        Text = _exam.Title;

        // Resume: restore saved answers.
        foreach (var a in _answers.GetBySession(_session.Id))
        {
            if (a.SelectedOptionId.HasValue) _selected[a.QuestionId] = a.SelectedOptionId.Value;
            if (!string.IsNullOrEmpty(a.EssayText)) _essays[a.QuestionId] = a.EssayText!;
        }

        _endsAt = _session.StartedAt.AddMinutes(_exam.DurationMinutes);
        InactivityService.Instance.Pause();

        if (AppConfig.EnableLockdown)
        {
            FormBorderStyle = FormBorderStyle.None;
            WindowState = FormWindowState.Maximized;
            TopMost = true;
            LockdownService.Enable();
        }
        else
        {
            WindowState = FormWindowState.Maximized;
        }

        BuildNavigator();
        ShowQuestion(0);

        if (DateTime.Now >= _endsAt)
        {
            // The time ran out while the exam was closed: submit right after the form is shown.
            lblTimer.Text = "00:00";
            BeginInvoke(new Action(AutoSubmit));
            return;
        }

        UpdateTimer();
        tmrExam.Start();
        tmrAutoSave.Start();
    }

    private void ExamForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (_allowClose || _questions.Count == 0) return;

        if (AppConfig.EnableLockdown)
        {
            e.Cancel = true; // must submit
            return;
        }

        // Development mode (lockdown off): allow leaving, the timer keeps running.
        if (!UI.Confirm("Leave the exam? Your answers are saved, but the timer keeps running."))
        {
            e.Cancel = true;
            return;
        }
        SavePending();
    }

    private void ExamForm_FormClosed(object? sender, FormClosedEventArgs e)
    {
        tmrExam.Stop();
        tmrAutoSave.Stop();
        LockdownService.Disable();
        InactivityService.Instance.Resume();
    }

    // ------------------------------------------------------------------ navigation
    private void BuildNavigator()
    {
        for (int i = 0; i < _questions.Count; i++)
        {
            var b = new Button
            {
                Text = (i + 1).ToString(),
                Width = 42,
                Height = 34,
                Margin = new Padding(3),
                Tag = i,
                FlatStyle = FlatStyle.Flat,
                UseVisualStyleBackColor = false
            };
            b.Click += (s, _) => ShowQuestion((int)((Button)s!).Tag!);
            _navButtons.Add(b);
            flpNav.Controls.Add(b);
        }
    }

    private bool IsAnswered(Question q) =>
        q.QType == QuestionTypes.Mcq
            ? _selected.ContainsKey(q.Id)
            : _essays.TryGetValue(q.Id, out var t) && !string.IsNullOrWhiteSpace(t);

    private void RefreshNavigator()
    {
        for (int i = 0; i < _navButtons.Count; i++)
        {
            var b = _navButtons[i];
            bool answered = IsAnswered(_questions[i]);
            bool current = i == _index;
            b.FlatAppearance.BorderColor = current ? Theme.Primary : Theme.Border;
            b.BackColor = current ? Theme.Primary : answered ? Theme.Answered : Color.White;
            b.ForeColor = current ? Color.White : Theme.Text;
        }
    }

    private void ShowQuestion(int index)
    {
        if (index < 0 || index >= _questions.Count) return;
        if (_index >= 0) SavePending();

        _index = index;
        var q = _questions[index];

        lblQuestionNo.Text = $"Question {index + 1} of {_questions.Count}   ({q.Points:0.##} pts)";
        txtQuestionText.Text = q.QuestionText;
        RenderAnswerControls(q);

        btnPrev.Enabled = index > 0;
        btnNext.Enabled = index < _questions.Count - 1;
        RefreshNavigator();
    }

    private void RenderAnswerControls(Question q)
    {
        pnlAnswer.SuspendLayout();
        foreach (Control c in pnlAnswer.Controls.Cast<Control>().ToList())
        {
            pnlAnswer.Controls.Remove(c);
            c.Dispose();
        }

        var font = new Font("Segoe UI", 11F);
        int width = Math.Max(300, pnlAnswer.ClientSize.Width - 48);

        if (q.QType == QuestionTypes.Mcq)
        {
            _selected.TryGetValue(q.Id, out int chosen);
            foreach (var opt in q.Options)
            {
                var rb = new RadioButton
                {
                    AutoSize = false,
                    Width = width,
                    Text = opt.OptionText,
                    Tag = opt.Id,
                    Font = font,
                    Margin = new Padding(4, 6, 4, 6),
                    Checked = _selected.ContainsKey(q.Id) && chosen == opt.Id
                };
                rb.Height = TextRenderer.MeasureText(rb.Text, font, new Size(width - 28, 0),
                    TextFormatFlags.WordBreak).Height + 12;

                int qid = q.Id;
                rb.CheckedChanged += (s, _) =>
                {
                    var r = (RadioButton)s!;
                    if (!r.Checked) return;
                    _selected[qid] = (int)r.Tag!;
                    _dirty.Add(qid);
                    RefreshNavigator();
                };
                pnlAnswer.Controls.Add(rb);
            }
        }
        else
        {
            var tb = new TextBox
            {
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                Font = font,
                Width = width,
                Height = Math.Max(200, pnlAnswer.ClientSize.Height - 30),
                Margin = new Padding(4),
                Text = _essays.TryGetValue(q.Id, out var existing) ? existing : ""
            };
            int qid = q.Id;
            tb.TextChanged += (s, _) =>
            {
                _essays[qid] = ((TextBox)s!).Text;
                _dirty.Add(qid);
                RefreshNavigator();
            };
            pnlAnswer.Controls.Add(tb);
        }
        pnlAnswer.ResumeLayout();
    }

    private void pnlAnswer_Resize(object? sender, EventArgs e)
    {
        if (_index >= 0 && _index < _questions.Count)
            RenderAnswerControls(_questions[_index]);
    }

    private void btnPrev_Click(object? sender, EventArgs e) => ShowQuestion(_index - 1);
    private void btnNext_Click(object? sender, EventArgs e) => ShowQuestion(_index + 1);

    // ------------------------------------------------------------------ saving / submitting
    private void SavePending()
    {
        foreach (int qid in _dirty.ToList())
        {
            int? option = _selected.TryGetValue(qid, out int s) ? s : null;
            _essays.TryGetValue(qid, out string? essay);
            try
            {
                _answers.SaveAnswer(_session.Id, qid, option, essay);
                _dirty.Remove(qid);
            }
            catch (Exception ex)
            {
                if (!_saveWarningShown)
                {
                    _saveWarningShown = true;
                    UI.Warn("Could not auto-save your answers (" + ex.Message +
                            "). The exam keeps going; saving is retried automatically.");
                }
            }
        }
    }

    private void tmrAutoSave_Tick(object? sender, EventArgs e) => SavePending();

    private void tmrExam_Tick(object? sender, EventArgs e) => UpdateTimer();

    private void UpdateTimer()
    {
        var remaining = _endsAt - DateTime.Now;
        if (remaining <= TimeSpan.Zero)
        {
            tmrExam.Stop();
            lblTimer.Text = "00:00";
            AutoSubmit();
            return;
        }
        lblTimer.Text = $"{(int)remaining.TotalMinutes:00}:{remaining.Seconds:00}";
        lblTimer.ForeColor = remaining.TotalSeconds <= 60 ? Color.OrangeRed : Color.White;
    }

    private void AutoSubmit()
    {
        if (_finishing) return;
        _finishing = true;
        UI.Info("Time is up. Your exam will now be submitted.");
        FinishExam();
    }

    private void btnSubmit_Click(object? sender, EventArgs e)
    {
        int unanswered = _questions.Count(q => !IsAnswered(q));
        string msg = unanswered > 0
            ? $"You have {unanswered} unanswered question(s).\n\nSubmit the exam anyway? This cannot be undone."
            : "Submit the exam? This cannot be undone.";
        if (!UI.Confirm(msg)) return;

        _finishing = true;
        FinishExam();
    }

    private void FinishExam()
    {
        tmrExam.Stop();
        tmrAutoSave.Stop();
        try
        {
            SavePending();
            _sessions.FinalizeSession(_session.Id);
            _allowClose = true;
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            UI.Error("Could not submit the exam: " + ex.Message + "\n\nPlease try again.");
            _finishing = false;
            tmrAutoSave.Start();
            tmrExam.Start();
        }
    }
}
