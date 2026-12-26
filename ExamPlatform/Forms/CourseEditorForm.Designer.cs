#nullable disable

namespace ExamPlatform.Forms
{
    partial class CourseEditorForm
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
            lblCode = new Label();
            txtCode = new TextBox();
            lblName = new Label();
            txtName = new TextBox();
            lblDescription = new Label();
            txtDescription = new TextBox();
            lblTeacher = new Label();
            cboTeacher = new ComboBox();
            chkActive = new CheckBox();
            SuspendLayout();
            // 
            // lblCode
            // 
            lblCode.Text = "Course code";
            lblCode.Location = new Point(12, 12);
            lblCode.AutoSize = true;
            lblCode.ForeColor = Color.FromArgb(75, 85, 99);
            lblCode.Name = "lblCode";
            lblCode.TabIndex = 0;
            // 
            // txtCode
            // 
            txtCode.Location = new Point(12, 32);
            txtCode.Size = new Size(160, 23);
            txtCode.MaxLength = 20;
            txtCode.Name = "txtCode";
            txtCode.TabIndex = 1;
            // 
            // lblName
            // 
            lblName.Text = "Course name";
            lblName.Location = new Point(12, 68);
            lblName.AutoSize = true;
            lblName.ForeColor = Color.FromArgb(75, 85, 99);
            lblName.Name = "lblName";
            lblName.TabIndex = 2;
            // 
            // txtName
            // 
            txtName.Location = new Point(12, 88);
            txtName.Size = new Size(336, 23);
            txtName.MaxLength = 150;
            txtName.Name = "txtName";
            txtName.TabIndex = 3;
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
            // lblTeacher
            // 
            lblTeacher.Text = "Teacher";
            lblTeacher.Location = new Point(12, 236);
            lblTeacher.AutoSize = true;
            lblTeacher.ForeColor = Color.FromArgb(75, 85, 99);
            lblTeacher.Name = "lblTeacher";
            lblTeacher.TabIndex = 6;
            // 
            // cboTeacher
            // 
            cboTeacher.Location = new Point(12, 256);
            cboTeacher.Size = new Size(336, 23);
            cboTeacher.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTeacher.Name = "cboTeacher";
            cboTeacher.TabIndex = 7;
            // 
            // chkActive
            // 
            chkActive.Text = "Course is active";
            chkActive.Location = new Point(12, 294);
            chkActive.AutoSize = true;
            chkActive.Checked = true;
            chkActive.UseVisualStyleBackColor = true;
            chkActive.Name = "chkActive";
            chkActive.TabIndex = 8;
            // 
            // CourseEditorForm
            // 
            ClientSize = new Size(360, 384);
            Text = "Course";
            Name = "CourseEditorForm";
            pnlContent.Controls.Add(lblCode);
            pnlContent.Controls.Add(txtCode);
            pnlContent.Controls.Add(lblName);
            pnlContent.Controls.Add(txtName);
            pnlContent.Controls.Add(lblDescription);
            pnlContent.Controls.Add(txtDescription);
            pnlContent.Controls.Add(lblTeacher);
            pnlContent.Controls.Add(cboTeacher);
            pnlContent.Controls.Add(chkActive);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCode;
        private TextBox txtCode;
        private Label lblName;
        private TextBox txtName;
        private Label lblDescription;
        private TextBox txtDescription;
        private Label lblTeacher;
        private ComboBox cboTeacher;
        private CheckBox chkActive;
    }
}
