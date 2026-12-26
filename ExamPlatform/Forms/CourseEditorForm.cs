using ExamPlatform.Data;
using ExamPlatform.Helpers;
using ExamPlatform.Models;

namespace ExamPlatform.Forms;

public partial class CourseEditorForm : DialogBase
{
    private readonly CourseRepository _repo = new();
    private Course? _editing;

    public CourseEditorForm()
    {
        InitializeComponent();
    }

    public CourseEditorForm(Course? course) : this()
    {
        _editing = course;
        Text = course == null ? "Add course" : "Edit course";

        var teachers = new UserRepository().GetByRole(Roles.Teacher, activeOnly: false);
        teachers.Insert(0, new User { Id = 0, FullName = "(none)" });
        cboTeacher.DisplayMember = "FullName";
        cboTeacher.ValueMember = "Id";
        cboTeacher.DataSource = teachers;

        if (course != null)
        {
            txtCode.Text = course.Code;
            txtName.Text = course.Name;
            txtDescription.Text = course.Description;
            chkActive.Checked = course.IsActive;
            cboTeacher.SelectedValue = course.TeacherId ?? 0;
        }
        else
        {
            cboTeacher.SelectedValue = 0;
        }

        // Teachers always own the courses they create / edit.
        if (Session.CurrentUser?.Role == Roles.Teacher)
        {
            cboTeacher.SelectedValue = Session.Current.Id;
            cboTeacher.Enabled = false;
        }
    }

    protected override bool OnSave()
    {
        string code = txtCode.Text.Trim();
        string name = txtName.Text.Trim();

        if (code.Length == 0 || name.Length == 0)
        {
            UI.Warn("Course code and name are required.");
            return false;
        }

        int excludeId = _editing?.Id ?? 0;
        if (_repo.CodeExists(code, excludeId))
        {
            UI.Warn("A course with this code already exists.");
            txtCode.Focus();
            return false;
        }

        int teacherSel = cboTeacher.SelectedValue is int v ? v : 0;
        int? teacherId = teacherSel > 0 ? teacherSel : null;
        if (Session.CurrentUser?.Role == Roles.Teacher) teacherId = Session.Current.Id;

        var course = _editing ?? new Course();
        course.Code = code;
        course.Name = name;
        course.Description = txtDescription.Text.Trim();
        course.TeacherId = teacherId;
        course.IsActive = chkActive.Checked;

        if (_editing == null) _repo.Create(course);
        else _repo.Update(course);
        return true;
    }
}
