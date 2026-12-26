#nullable disable

namespace ExamPlatform.Forms
{
    partial class EnrollStudentsForm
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
            clbStudents = new CheckedListBox();
            lblInfo = new Label();
            SuspendLayout();
            // 
            // clbStudents
            // 
            clbStudents.Dock = DockStyle.Fill;
            clbStudents.CheckOnClick = true;
            clbStudents.IntegralHeight = false;
            clbStudents.BorderStyle = BorderStyle.FixedSingle;
            clbStudents.Name = "clbStudents";
            clbStudents.TabIndex = 0;
            // 
            // lblInfo
            // 
            lblInfo.Dock = DockStyle.Top;
            lblInfo.AutoSize = false;
            lblInfo.Height = 28;
            lblInfo.ForeColor = Color.FromArgb(75, 85, 99);
            lblInfo.TextAlign = ContentAlignment.MiddleLeft;
            lblInfo.Text = "Tick the students enrolled in this course:";
            lblInfo.Name = "lblInfo";
            lblInfo.TabIndex = 1;
            // 
            // EnrollStudentsForm
            // 
            ClientSize = new Size(360, 384);
            Text = "Enroll students";
            Name = "EnrollStudentsForm";
            pnlContent.Controls.Add(clbStudents);
            pnlContent.Controls.Add(lblInfo);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckedListBox clbStudents;
        private Label lblInfo;
    }
}
