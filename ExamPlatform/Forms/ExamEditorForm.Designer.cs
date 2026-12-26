#nullable disable

namespace ExamPlatform.Forms
{
    partial class ExamEditorForm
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
            lblCourse = new Label();
            cboCourse = new ComboBox();
            lblTitle = new Label();
            txtTitle = new TextBox();
            lblDescription = new Label();
            txtDescription = new TextBox();
            lblDuration = new Label();
            numDuration = new NumericUpDown();
            lblMinutes = new Label();
            SuspendLayout();
            // 
            // lblCourse
            // 
            lblCourse.Text = "Course";
            lblCourse.Location = new Point(12, 12);
            lblCourse.AutoSize = true;
            lblCourse.ForeColor = Color.FromArgb(75, 85, 99);
            lblCourse.Name = "lblCourse";
            lblCourse.TabIndex = 0;
            // 
            // cboCourse
            // 
            cboCourse.Location = new Point(12, 32);
            cboCourse.Size = new Size(336, 23);
            cboCourse.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCourse.Name = "cboCourse";
            cboCourse.TabIndex = 1;
            // 
            // lblTitle
            // 
            lblTitle.Text = "Title";
            lblTitle.Location = new Point(12, 68);
            lblTitle.AutoSize = true;
            lblTitle.ForeColor = Color.FromArgb(75, 85, 99);
            lblTitle.Name = "lblTitle";
            lblTitle.TabIndex = 2;
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(12, 88);
            txtTitle.Size = new Size(336, 23);
            txtTitle.MaxLength = 150;
            txtTitle.Name = "txtTitle";
            txtTitle.TabIndex = 3;
            // 
            // lblDescription
            // 
            lblDescription.Text = "Description";
            lblDescription.Location = new Point(12, 124);
            lblDescription.AutoSize = true;
            lblDescription.ForeColor = Color.FromArgb(75, 85, 99);
            lblDescription.Name = "lblDescription";
            lblDescription.TabIndex = 4;
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(12, 144);
            txtDescription.Size = new Size(336, 80);
            txtDescription.Multiline = true;
            txtDescription.AcceptsReturn = true;
            txtDescription.ScrollBars = ScrollBars.Vertical;
            txtDescription.MaxLength = 500;
            txtDescription.Name = "txtDescription";
            txtDescription.TabIndex = 5;
            // 
            // lblDuration
            // 
            lblDuration.Text = "Duration";
            lblDuration.Location = new Point(12, 240);
            lblDuration.AutoSize = true;
            lblDuration.ForeColor = Color.FromArgb(75, 85, 99);
            lblDuration.Name = "lblDuration";
            lblDuration.TabIndex = 6;
            // 
            // numDuration
            // 
            numDuration.Location = new Point(12, 260);
            numDuration.Size = new Size(90, 23);
            numDuration.Minimum = 1M;
            numDuration.Maximum = 600M;
            numDuration.Value = 30M;
            numDuration.Name = "numDuration";
            numDuration.TabIndex = 7;
            // 
            // lblMinutes
            // 
            lblMinutes.Text = "minutes";
            lblMinutes.Location = new Point(110, 264);
            lblMinutes.AutoSize = true;
            lblMinutes.ForeColor = Color.FromArgb(75, 85, 99);
            lblMinutes.Name = "lblMinutes";
            lblMinutes.TabIndex = 8;
            // 
            // ExamEditorForm
            // 
            ClientSize = new Size(360, 364);
            Text = "Exam";
            Name = "ExamEditorForm";
            pnlContent.Controls.Add(lblCourse);
            pnlContent.Controls.Add(cboCourse);
            pnlContent.Controls.Add(lblTitle);
            pnlContent.Controls.Add(txtTitle);
            pnlContent.Controls.Add(lblDescription);
            pnlContent.Controls.Add(txtDescription);
            pnlContent.Controls.Add(lblDuration);
            pnlContent.Controls.Add(numDuration);
            pnlContent.Controls.Add(lblMinutes);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCourse;
        private ComboBox cboCourse;
        private Label lblTitle;
        private TextBox txtTitle;
        private Label lblDescription;
        private TextBox txtDescription;
        private Label lblDuration;
        private NumericUpDown numDuration;
        private Label lblMinutes;
    }
}
