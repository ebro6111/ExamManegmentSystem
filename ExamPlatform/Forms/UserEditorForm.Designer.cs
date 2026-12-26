#nullable disable

namespace ExamPlatform.Forms
{
    partial class UserEditorForm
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
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblFullName = new Label();
            txtFullName = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblRole = new Label();
            cboRole = new ComboBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            chkActive = new CheckBox();
            SuspendLayout();
            // 
            // lblUsername
            // 
            lblUsername.Text = "Username";
            lblUsername.Location = new Point(12, 12);
            lblUsername.AutoSize = true;
            lblUsername.ForeColor = Color.FromArgb(75, 85, 99);
            lblUsername.Name = "lblUsername";
            lblUsername.TabIndex = 0;
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(12, 32);
            txtUsername.Size = new Size(336, 23);
            txtUsername.MaxLength = 50;
            txtUsername.Name = "txtUsername";
            txtUsername.TabIndex = 1;
            // 
            // lblFullName
            // 
            lblFullName.Text = "Full name";
            lblFullName.Location = new Point(12, 68);
            lblFullName.AutoSize = true;
            lblFullName.ForeColor = Color.FromArgb(75, 85, 99);
            lblFullName.Name = "lblFullName";
            lblFullName.TabIndex = 2;
            // 
            // txtFullName
            // 
            txtFullName.Location = new Point(12, 88);
            txtFullName.Size = new Size(336, 23);
            txtFullName.MaxLength = 100;
            txtFullName.Name = "txtFullName";
            txtFullName.TabIndex = 3;
            // 
            // lblEmail
            // 
            lblEmail.Text = "Email";
            lblEmail.Location = new Point(12, 124);
            lblEmail.AutoSize = true;
            lblEmail.ForeColor = Color.FromArgb(75, 85, 99);
            lblEmail.Name = "lblEmail";
            lblEmail.TabIndex = 4;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(12, 144);
            txtEmail.Size = new Size(336, 23);
            txtEmail.MaxLength = 150;
            txtEmail.Name = "txtEmail";
            txtEmail.TabIndex = 5;
            // 
            // lblRole
            // 
            lblRole.Text = "Role";
            lblRole.Location = new Point(12, 180);
            lblRole.AutoSize = true;
            lblRole.ForeColor = Color.FromArgb(75, 85, 99);
            lblRole.Name = "lblRole";
            lblRole.TabIndex = 6;
            // 
            // cboRole
            // 
            cboRole.Items.AddRange(new object[] { "Admin", "Teacher", "Student" });
            cboRole.Location = new Point(12, 200);
            cboRole.Size = new Size(160, 23);
            cboRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRole.Name = "cboRole";
            cboRole.TabIndex = 7;
            // 
            // lblPassword
            // 
            lblPassword.Text = "Initial password";
            lblPassword.Location = new Point(12, 236);
            lblPassword.AutoSize = true;
            lblPassword.ForeColor = Color.FromArgb(75, 85, 99);
            lblPassword.Name = "lblPassword";
            lblPassword.TabIndex = 8;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(12, 256);
            txtPassword.Size = new Size(336, 23);
            txtPassword.UseSystemPasswordChar = true;
            txtPassword.MaxLength = 100;
            txtPassword.Name = "txtPassword";
            txtPassword.TabIndex = 9;
            // 
            // chkActive
            // 
            chkActive.Text = "Account is active";
            chkActive.Location = new Point(12, 292);
            chkActive.AutoSize = true;
            chkActive.Checked = true;
            chkActive.UseVisualStyleBackColor = true;
            chkActive.Name = "chkActive";
            chkActive.TabIndex = 10;
            // 
            // UserEditorForm
            // 
            ClientSize = new Size(360, 384);
            Text = "User";
            Name = "UserEditorForm";
            pnlContent.Controls.Add(lblUsername);
            pnlContent.Controls.Add(txtUsername);
            pnlContent.Controls.Add(lblFullName);
            pnlContent.Controls.Add(txtFullName);
            pnlContent.Controls.Add(lblEmail);
            pnlContent.Controls.Add(txtEmail);
            pnlContent.Controls.Add(lblRole);
            pnlContent.Controls.Add(cboRole);
            pnlContent.Controls.Add(lblPassword);
            pnlContent.Controls.Add(txtPassword);
            pnlContent.Controls.Add(chkActive);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblFullName;
        private TextBox txtFullName;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblRole;
        private ComboBox cboRole;
        private Label lblPassword;
        private TextBox txtPassword;
        private CheckBox chkActive;
    }
}
