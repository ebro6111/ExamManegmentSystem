using ExamPlatform.Data;
using ExamPlatform.Helpers;
using ExamPlatform.Models;

namespace ExamPlatform.Forms;

public partial class EnrollStudentsForm : DialogBase
{
    private Course? _course;
    private readonly List<int> _keep = new(); // enrolled students that are not listed (inactive)

    public EnrollStudentsForm()
    {
        InitializeComponent();
    }

    public EnrollStudentsForm(Course course) : this()
    {
        _course = course;
        Text = $"Enroll students - {course.Code}";

        var students = new UserRepository().GetByRole(Roles.Student);
        var enrolled = new CourseRepository().GetEnrolledStudentIds(course.Id).ToHashSet();

        foreach (var s in students)
            clbStudents.Items.Add(s, enrolled.Contains(s.Id));

        _keep.AddRange(enrolled.Except(students.Select(s => s.Id)));
    }

    protected override bool OnSave()
    {
        if (_course == null) return false;
        var ids = clbStudents.CheckedItems.Cast<User>().Select(u => u.Id).Concat(_keep);
        new CourseRepository().SetEnrollments(_course.Id, ids);
        return true;
    }
}
