#nullable disable
using ExamPlatform.Controls;

namespace ExamPlatform.Forms
{
    partial class TeacherDashboardForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            tabCourses = new TabPage();
            tabExams = new TabPage();
            tabGrade = new TabPage();
            tabResults = new TabPage();
            ucCourses = new ManageCoursesControl();
            ucExams = new ManageExamsControl();
            ucGrade = new GradeAnswersControl();
            ucResults = new ViewResultsControl();
            SuspendLayout();
            // 
            // tabCourses
            // 
            tabCourses.Text = "My Courses";
            tabCourses.Padding = new Padding(0);
            tabCourses.BackColor = Color.White;
            tabCourses.UseVisualStyleBackColor = false;
            tabCourses.Name = "tabCourses";
            // 
            // tabExams
            // 
            tabExams.Text = "Exams";
            tabExams.Padding = new Padding(0);
            tabExams.BackColor = Color.White;
            tabExams.UseVisualStyleBackColor = false;
            tabExams.Name = "tabExams";
            // 
            // tabGrade
            // 
            tabGrade.Text = "Grade Answers";
            tabGrade.Padding = new Padding(0);
            tabGrade.BackColor = Color.White;
            tabGrade.UseVisualStyleBackColor = false;
            tabGrade.Name = "tabGrade";
            // 
            // tabResults
            // 
            tabResults.Text = "Results";
            tabResults.Padding = new Padding(0);
            tabResults.BackColor = Color.White;
            tabResults.UseVisualStyleBackColor = false;
            tabResults.Name = "tabResults";
            // 
            // ucCourses
            // 
            ucCourses.Dock = DockStyle.Fill;
            ucCourses.Name = "ucCourses";
            ucCourses.TabIndex = 0;
            // 
            // ucExams
            // 
            ucExams.Dock = DockStyle.Fill;
            ucExams.Name = "ucExams";
            ucExams.TabIndex = 0;
            // 
            // ucGrade
            // 
            ucGrade.Dock = DockStyle.Fill;
            ucGrade.Name = "ucGrade";
            ucGrade.TabIndex = 0;
            // 
            // ucResults
            // 
            ucResults.Dock = DockStyle.Fill;
            ucResults.Name = "ucResults";
            ucResults.TabIndex = 0;
            // 
            // TeacherDashboardForm
            // 
            Text = "ExamPlatform - Teacher";
            Name = "TeacherDashboardForm";
            tabMain.Controls.Add(tabCourses);
            tabMain.Controls.Add(tabExams);
            tabMain.Controls.Add(tabGrade);
            tabMain.Controls.Add(tabResults);
            tabCourses.Controls.Add(ucCourses);
            tabExams.Controls.Add(ucExams);
            tabGrade.Controls.Add(ucGrade);
            tabResults.Controls.Add(ucResults);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TabPage tabCourses;
        private TabPage tabExams;
        private TabPage tabGrade;
        private TabPage tabResults;
        private ManageCoursesControl ucCourses;
        private ManageExamsControl ucExams;
        private GradeAnswersControl ucGrade;
        private ViewResultsControl ucResults;
    }
}
