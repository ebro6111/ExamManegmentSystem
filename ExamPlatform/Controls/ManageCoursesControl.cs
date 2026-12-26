using System.Data;
using ExamPlatform.Data;
using ExamPlatform.Forms;
using ExamPlatform.Helpers;
using ExamPlatform.Models;
using ExamPlatform.Services;

namespace ExamPlatform.Controls;

public partial class ManageCoursesControl : UserControl, IRefreshable
{
    private readonly CourseRepository _repo = new();

    public ManageCoursesControl()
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
        int? selected = UI.SelectedId(dgvCourses);
        dgvCourses.DataSource = _repo.GetTable(Session.TeacherFilter);
        UI.SelectRow(dgvCourses, "Id", selected);
    }

    private Course? SelectedCourse()
    {
        int? id = UI.SelectedId(dgvCourses);
        if (id == null)
        {
            UI.Info("Select a course first.");
            return null;
        }
        return _repo.GetById(id.Value);
    }

    private void btnAdd_Click(object? sender, EventArgs e)
    {
        using var f = new CourseEditorForm(null);
        if (f.ShowDialog(FindForm()) == DialogResult.OK) RefreshData();
    }

    private void btnEdit_Click(object? sender, EventArgs e)
    {
        var course = SelectedCourse();
        if (course == null) return;
        using var f = new CourseEditorForm(course);
        if (f.ShowDialog(FindForm()) == DialogResult.OK) RefreshData();
    }

    private void btnEnroll_Click(object? sender, EventArgs e)
    {
        var course = SelectedCourse();
        if (course == null) return;
        using var f = new EnrollStudentsForm(course);
        if (f.ShowDialog(FindForm()) == DialogResult.OK) RefreshData();
    }

    private void btnDelete_Click(object? sender, EventArgs e)
    {
        var course = SelectedCourse();
        if (course == null) return;
        if (!UI.Confirm($"Delete course '{course.Code}' permanently?\n\n" +
                        "Its exams, questions, results and enrollments are deleted too. " +
                        "(Setting the course inactive keeps the data.)"))
            return;

        try
        {
            _repo.Delete(course.Id);
            RefreshData();
        }
        catch (Exception ex)
        {
            UI.Error("Could not delete the course.\n\n" + ex.Message);
        }
    }

    private void btnRefresh_Click(object? sender, EventArgs e) => RefreshData();
}
