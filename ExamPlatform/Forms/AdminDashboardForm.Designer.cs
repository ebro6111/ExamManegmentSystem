#nullable disable
using ExamPlatform.Controls;

namespace ExamPlatform.Forms
{
    partial class AdminDashboardForm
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
            tabUsers = new TabPage();
            tabCourses = new TabPage();
            tabExams = new TabPage();
            tabResults = new TabPage();
            ucUsers = new ManageUsersControl();
            ucCourses = new ManageCoursesControl();
            ucExams = new ManageExamsControl();
            ucResults = new ViewResultsControl();
            SuspendLayout();
            // 
            // tabUsers
            // 
            tabUsers.Text = "Users";
            tabUsers.Padding = new Padding(0);
            tabUsers.BackColor = Color.White;
            tabUsers.UseVisualStyleBackColor = false;
            tabUsers.Name = "tabUsers";
            // 
            // tabCourses
            // 
            tabCourses.Text = "Courses";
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
            // tabResults
            // 
            tabResults.Text = "Results";
            tabResults.Padding = new Padding(0);
            tabResults.BackColor = Color.White;
            tabResults.UseVisualStyleBackColor = false;
            tabResults.Name = "tabResults";
            // 
            // ucUsers
            // 
            ucUsers.Dock = DockStyle.Fill;
            ucUsers.Name = "ucUsers";
            ucUsers.TabIndex = 0;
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
            // ucResults
            // 
            ucResults.Dock = DockStyle.Fill;
            ucResults.Name = "ucResults";
            ucResults.TabIndex = 0;
            // 
            // AdminDashboardForm
            // 
            Text = "ExamPlatform - Administrator";
            Name = "AdminDashboardForm";
            tabMain.Controls.Add(tabUsers);
            tabMain.Controls.Add(tabCourses);
            tabMain.Controls.Add(tabExams);
            tabMain.Controls.Add(tabResults);
            tabUsers.Controls.Add(ucUsers);
            tabCourses.Controls.Add(ucCourses);
            tabExams.Controls.Add(ucExams);
            tabResults.Controls.Add(ucResults);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TabPage tabUsers;
        private TabPage tabCourses;
        private TabPage tabExams;
        private TabPage tabResults;
        private ManageUsersControl ucUsers;
        private ManageCoursesControl ucCourses;
        private ManageExamsControl ucExams;
        private ViewResultsControl ucResults;
    }
}
