#nullable disable
using ExamPlatform.Controls;

namespace ExamPlatform.Forms
{
    partial class StudentDashboardForm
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
            tabAvailable = new TabPage();
            tabResults = new TabPage();
            tabProfile = new TabPage();
            ucAvailable = new AvailableExamsControl();
            ucResults = new StudentResultsControl();
            ucProfile = new StudentProfileControl();
            SuspendLayout();
            // 
            // tabAvailable
            // 
            tabAvailable.Text = "Available Exams";
            tabAvailable.Padding = new Padding(0);
            tabAvailable.BackColor = Color.White;
            tabAvailable.UseVisualStyleBackColor = false;
            tabAvailable.Name = "tabAvailable";
            // 
            // tabResults
            // 
            tabResults.Text = "My Results";
            tabResults.Padding = new Padding(0);
            tabResults.BackColor = Color.White;
            tabResults.UseVisualStyleBackColor = false;
            tabResults.Name = "tabResults";
            // 
            // tabProfile
            // 
            tabProfile.Text = "Profile";
            tabProfile.Padding = new Padding(0);
            tabProfile.BackColor = Color.White;
            tabProfile.UseVisualStyleBackColor = false;
            tabProfile.Name = "tabProfile";
            // 
            // ucAvailable
            // 
            ucAvailable.Dock = DockStyle.Fill;
            ucAvailable.Name = "ucAvailable";
            ucAvailable.TabIndex = 0;
            // 
            // ucResults
            // 
            ucResults.Dock = DockStyle.Fill;
            ucResults.Name = "ucResults";
            ucResults.TabIndex = 0;
            // 
            // ucProfile
            // 
            ucProfile.Dock = DockStyle.Fill;
            ucProfile.Name = "ucProfile";
            ucProfile.TabIndex = 0;
            // 
            // StudentDashboardForm
            // 
            Text = "ExamPlatform - Student";
            Name = "StudentDashboardForm";
            tabMain.Controls.Add(tabAvailable);
            tabMain.Controls.Add(tabResults);
            tabMain.Controls.Add(tabProfile);
            tabAvailable.Controls.Add(ucAvailable);
            tabResults.Controls.Add(ucResults);
            tabProfile.Controls.Add(ucProfile);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TabPage tabAvailable;
        private TabPage tabResults;
        private TabPage tabProfile;
        private AvailableExamsControl ucAvailable;
        private StudentResultsControl ucResults;
        private StudentProfileControl ucProfile;
    }
}
