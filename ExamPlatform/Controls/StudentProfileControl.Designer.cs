#nullable disable

namespace ExamPlatform.Controls
{
    partial class StudentProfileControl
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

        #region Component Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            lblProfileTitle = new Label();
            lblNameCaption = new Label();
            lblNameValue = new Label();
            lblUserCaption = new Label();
            lblUserValue = new Label();
            lblEmailCaption = new Label();
            lblEmailValue = new Label();
            lblRoleCaption = new Label();
            lblRoleValue = new Label();
            lblCoursesCaption = new Label();
            lblCoursesValue = new Label();
            btnChangePassword = new Button();
            SuspendLayout();
            // 
            // lblProfileTitle
            // 
            lblProfileTitle.AutoSize = true;
            lblProfileTitle.Location = new Point(32, 28);
            lblProfileTitle.ForeColor = Color.FromArgb(31, 41, 55);
            lblProfileTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblProfileTitle.Text = "My profile";
            lblProfileTitle.Name = "lblProfileTitle";
            lblProfileTitle.TabIndex = 0;
            // 
            // lblNameCaption
            // 
            lblNameCaption.AutoSize = true;
            lblNameCaption.Location = new Point(32, 82);
            lblNameCaption.ForeColor = Color.FromArgb(107, 114, 128);
            lblNameCaption.Text = "Full name";
            lblNameCaption.Name = "lblNameCaption";
            lblNameCaption.TabIndex = 1;
            // 
            // lblNameValue
            // 
            lblNameValue.AutoSize = false;
            lblNameValue.Location = new Point(190, 80);
            lblNameValue.Size = new Size(600, 24);
            lblNameValue.ForeColor = Color.FromArgb(31, 41, 55);
            lblNameValue.Font = new Font("Segoe UI", 10.5F);
            lblNameValue.Text = "";
            lblNameValue.Name = "lblNameValue";
            lblNameValue.TabIndex = 2;
            // 
            // lblUserCaption
            // 
            lblUserCaption.AutoSize = true;
            lblUserCaption.Location = new Point(32, 116);
            lblUserCaption.ForeColor = Color.FromArgb(107, 114, 128);
            lblUserCaption.Text = "Username";
            lblUserCaption.Name = "lblUserCaption";
            lblUserCaption.TabIndex = 3;
            // 
            // lblUserValue
            // 
            lblUserValue.AutoSize = false;
            lblUserValue.Location = new Point(190, 114);
            lblUserValue.Size = new Size(600, 24);
            lblUserValue.ForeColor = Color.FromArgb(31, 41, 55);
            lblUserValue.Font = new Font("Segoe UI", 10.5F);
            lblUserValue.Text = "";
            lblUserValue.Name = "lblUserValue";
            lblUserValue.TabIndex = 4;
            // 
            // lblEmailCaption
            // 
            lblEmailCaption.AutoSize = true;
            lblEmailCaption.Location = new Point(32, 150);
            lblEmailCaption.ForeColor = Color.FromArgb(107, 114, 128);
            lblEmailCaption.Text = "Email";
            lblEmailCaption.Name = "lblEmailCaption";
            lblEmailCaption.TabIndex = 5;
            // 
            // lblEmailValue
            // 
            lblEmailValue.AutoSize = false;
            lblEmailValue.Location = new Point(190, 148);
            lblEmailValue.Size = new Size(600, 24);
            lblEmailValue.ForeColor = Color.FromArgb(31, 41, 55);
            lblEmailValue.Font = new Font("Segoe UI", 10.5F);
            lblEmailValue.Text = "";
            lblEmailValue.Name = "lblEmailValue";
            lblEmailValue.TabIndex = 6;
            // 
            // lblRoleCaption
            // 
            lblRoleCaption.AutoSize = true;
            lblRoleCaption.Location = new Point(32, 184);
            lblRoleCaption.ForeColor = Color.FromArgb(107, 114, 128);
            lblRoleCaption.Text = "Role";
            lblRoleCaption.Name = "lblRoleCaption";
            lblRoleCaption.TabIndex = 7;
            // 
            // lblRoleValue
            // 
            lblRoleValue.AutoSize = false;
            lblRoleValue.Location = new Point(190, 182);
            lblRoleValue.Size = new Size(600, 24);
            lblRoleValue.ForeColor = Color.FromArgb(31, 41, 55);
            lblRoleValue.Font = new Font("Segoe UI", 10.5F);
            lblRoleValue.Text = "";
            lblRoleValue.Name = "lblRoleValue";
            lblRoleValue.TabIndex = 8;
            // 
            // lblCoursesCaption
            // 
            lblCoursesCaption.AutoSize = true;
            lblCoursesCaption.Location = new Point(32, 218);
            lblCoursesCaption.ForeColor = Color.FromArgb(107, 114, 128);
            lblCoursesCaption.Text = "Enrolled courses";
            lblCoursesCaption.Name = "lblCoursesCaption";
            lblCoursesCaption.TabIndex = 9;
            // 
            // lblCoursesValue
            // 
            lblCoursesValue.AutoSize = false;
            lblCoursesValue.Location = new Point(190, 216);
            lblCoursesValue.Size = new Size(600, 100);
            lblCoursesValue.ForeColor = Color.FromArgb(31, 41, 55);
            lblCoursesValue.Font = new Font("Segoe UI", 10.5F);
            lblCoursesValue.Text = "";
            lblCoursesValue.Name = "lblCoursesValue";
            lblCoursesValue.TabIndex = 10;
            // 
            // btnChangePassword
            // 
            btnChangePassword.Text = "Change password";
            btnChangePassword.Location = new Point(32, 340);
            btnChangePassword.Size = new Size(160, 36);
            btnChangePassword.FlatStyle = FlatStyle.Flat;
            btnChangePassword.BackColor = Color.FromArgb(37, 99, 235);
            btnChangePassword.ForeColor = Color.FromArgb(255, 255, 255);
            btnChangePassword.Cursor = Cursors.Hand;
            btnChangePassword.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnChangePassword.UseVisualStyleBackColor = false;
            btnChangePassword.FlatAppearance.BorderSize = 0;
            btnChangePassword.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            btnChangePassword.FlatAppearance.MouseDownBackColor = Color.FromArgb(30, 64, 175);
            btnChangePassword.Name = "btnChangePassword";
            btnChangePassword.TabIndex = 11;
            btnChangePassword.Click += btnChangePassword_Click;
            // 
            // StudentProfileControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Size = new Size(1000, 600);
            Name = "StudentProfileControl";
            Controls.Add(lblProfileTitle);
            Controls.Add(lblNameCaption);
            Controls.Add(lblNameValue);
            Controls.Add(lblUserCaption);
            Controls.Add(lblUserValue);
            Controls.Add(lblEmailCaption);
            Controls.Add(lblEmailValue);
            Controls.Add(lblRoleCaption);
            Controls.Add(lblRoleValue);
            Controls.Add(lblCoursesCaption);
            Controls.Add(lblCoursesValue);
            Controls.Add(btnChangePassword);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblProfileTitle;
        private Label lblNameCaption;
        private Label lblNameValue;
        private Label lblUserCaption;
        private Label lblUserValue;
        private Label lblEmailCaption;
        private Label lblEmailValue;
        private Label lblRoleCaption;
        private Label lblRoleValue;
        private Label lblCoursesCaption;
        private Label lblCoursesValue;
        private Button btnChangePassword;
    }
}
