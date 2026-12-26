using ExamPlatform.Data;
using ExamPlatform.Helpers;
using ExamPlatform.Models;

namespace ExamPlatform.Forms;

public partial class ExamEditorForm : DialogBase
{
    private readonly ExamRepository _repo = new();
    private Exam? _editing;

    public ExamEditorForm()
    {
        InitializeComponent();
    }

    public ExamEditorForm(Exam? exam) : this()
    {
        _editing = exam;
        Text = exam == null ? "Add exam" : "Edit exam";

        var courses = new CourseRepository().GetList(Session.TeacherFilter, activeOnly: exam == null);
        cboCourse.DisplayMember = "Name";
        cboCourse.ValueMember = "Id";
        cboCourse.DataSource = courses;

        if (exam != null)
        {
            cboCourse.SelectedValue = exam.CourseId;
            txtTitle.Text = exam.Title;
            txtDescription.Text = exam.Description;
            numDuration.Value = Math.Max(numDuration.Minimum, Math.Min(numDuration.Maximum, exam.DurationMinutes));
        }
    }

    protected override bool OnSave()
    {
        if (cboCourse.SelectedValue is not int courseId)
        {
            UI.Warn("Select a course (create one first if the list is empty).");
            return false;
        }

        string title = txtTitle.Text.Trim();
        if (title.Length == 0)
        {
            UI.Warn("Enter the exam title.");
            txtTitle.Focus();
            return false;
        }

        var exam = _editing ?? new Exam();
        exam.CourseId = courseId;
        exam.Title = title;
        exam.Description = txtDescription.Text.Trim();
        exam.DurationMinutes = (int)numDuration.Value;

        if (_editing == null) _repo.Create(exam);
        else _repo.Update(exam);
        return true;
    }
}
