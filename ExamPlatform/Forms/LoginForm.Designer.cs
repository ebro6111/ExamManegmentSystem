#nullable disable

namespace ExamPlatform.Forms
{
    partial class LoginForm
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
            pnlBrand = new Panel();
            lblTitle = new Label();
            lblTagline = new Label();
            lblSignIn = new Label();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            chkShowPassword = new CheckBox();
            lblMessage = new Label();
            btnLogin = new Button();
            btnExit = new Button();
            tmrLockout = new System.Windows.Forms.Timer(components);
            SuspendLayout();
            // 
            // pnlBrand
            // 
            pnlBrand.Dock = DockStyle.Top;
            pnlBrand.Height = 170;
            pnlBrand.BackColor = Color.FromArgb(30, 41, 59);
            pnlBrand.Name = "pnlBrand";
            pnlBrand.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = false;
            lblTitle.Location = new Point(0, 46);
            lblTitle.Size = new Size(420, 52);
            lblTitle.ForeColor = Color.White;
            lblTitle.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.Text = "ExamPlatform";
            lblTitle.Name = "lblTitle";
            lblTitle.TabIndex = 0;
            // 
            // lblTagline
            // 
            lblTagline.AutoSize = false;
            lblTagline.Location = new Point(0, 100);
            lblTagline.Size = new Size(420, 26);
            lblTagline.ForeColor = Color.FromArgb(148, 163, 184);
            lblTagline.Font = new Font("Segoe UI", 10F);
            lblTagline.TextAlign = ContentAlignment.MiddleCenter;
            lblTagline.Text = "Online examination platform";
            lblTagline.Name = "lblTagline";
            lblTagline.TabIndex = 1;
            // 
            // lblSignIn
            // 
            lblSignIn.AutoSize = true;
            lblSignIn.Location = new Point(32, 192);
            lblSignIn.ForeColor = Color.FromArgb(31, 41, 55);
            lblSignIn.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblSignIn.Text = "Sign in to your account";
            lblSignIn.Name = "lblSignIn";
            lblSignIn.TabIndex = 1;
            // 
            // lblUsername
            // 
            lblUsername.Text = "&Username";
            lblUsername.Location = new Point(32, 236);
            lblUsername.AutoSize = true;
            lblUsername.ForeColor = Color.FromArgb(75, 85, 99);
            lblUsername.Name = "lblUsername";
            lblUsername.TabIndex = 2;
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(32, 256);
            txtUsername.Size = new Size(356, 27);
            txtUsername.Font = new Font("Segoe UI", 11F);
            txtUsername.MaxLength = 50;
            txtUsername.Name = "txtUsername";
            txtUsername.TabIndex = 3;
            // 
            // lblPassword
            // 
            lblPassword.Text = "&Password";
            lblPassword.Location = new Point(32, 302);
            lblPassword.AutoSize = true;
            lblPassword.ForeColor = Color.FromArgb(75, 85, 99);
            lblPassword.Name = "lblPassword";
            lblPassword.TabIndex = 4;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(32, 322);
            txtPassword.Size = new Size(356, 27);
            txtPassword.Font = new Font("Segoe UI", 11F);
            txtPassword.MaxLength = 100;
            txtPassword.UseSystemPasswordChar = true;
            txtPassword.Name = "txtPassword";
            txtPassword.TabIndex = 5;
            // 
            // chkShowPassword
            // 
            chkShowPassword.AutoSize = true;
            chkShowPassword.Location = new Point(32, 360);
            chkShowPassword.Text = "&Show password";
            chkShowPassword.ForeColor = Color.FromArgb(75, 85, 99);
            chkShowPassword.UseVisualStyleBackColor = true;
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.TabIndex = 6;
            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;
            // 
            // lblMessage
            // 
            lblMessage.AutoSize = false;
            lblMessage.Location = new Point(32, 388);
            lblMessage.Size = new Size(356, 38);
            lblMessage.ForeColor = Color.FromArgb(220, 38, 38);
            lblMessage.Text = "";
            lblMessage.Name = "lblMessage";
            lblMessage.TabIndex = 7;
            // 
            // btnLogin
            // 
            btnLogin.Text = "&Log in";
            btnLogin.Location = new Point(32, 432);
            btnLogin.Size = new Size(356, 44);
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.BackColor = Color.FromArgb(37, 99, 235);
            btnLogin.ForeColor = Color.FromArgb(255, 255, 255);
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            btnLogin.FlatAppearance.MouseDownBackColor = Color.FromArgb(30, 64, 175);
            btnLogin.Name = "btnLogin";
            btnLogin.TabIndex = 8;
            btnLogin.Click += btnLogin_Click;
            // 
            // btnExit
            // 
            btnExit.Text = "E&xit";
            btnExit.Location = new Point(32, 484);
            btnExit.Size = new Size(356, 34);
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.BackColor = Color.FromArgb(255, 255, 255);
            btnExit.ForeColor = Color.FromArgb(31, 41, 55);
            btnExit.Cursor = Cursors.Hand;
            btnExit.Font = new Font("Segoe UI", 9F);
            btnExit.UseVisualStyleBackColor = false;
            btnExit.FlatAppearance.BorderSize = 1;
            btnExit.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnExit.FlatAppearance.MouseOverBackColor = Color.FromArgb(243, 244, 246);
            btnExit.FlatAppearance.MouseDownBackColor = Color.FromArgb(229, 231, 235);
            btnExit.DialogResult = DialogResult.Cancel;
            btnExit.Name = "btnExit";
            btnExit.TabIndex = 9;
            // 
            // tmrLockout
            // 
            tmrLockout.Interval = 1000;
            tmrLockout.Tick += tmrLockout_Tick;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Font = new Font("Segoe UI", 9F);
            AcceptButton = btnLogin;
            CancelButton = btnExit;
            ClientSize = new Size(420, 540);
            BackColor = Color.White;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ExamPlatform - Login";
            Name = "LoginForm";
            Controls.Add(pnlBrand);
            pnlBrand.Controls.Add(lblTitle);
            pnlBrand.Controls.Add(lblTagline);
            Controls.Add(lblSignIn);
            Controls.Add(lblUsername);
            Controls.Add(txtUsername);
            Controls.Add(lblPassword);
            Controls.Add(txtPassword);
            Controls.Add(chkShowPassword);
            Controls.Add(lblMessage);
            Controls.Add(btnLogin);
            Controls.Add(btnExit);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlBrand;
        private Label lblTitle;
        private Label lblTagline;
        private Label lblSignIn;
        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblPassword;
        private TextBox txtPassword;
        private CheckBox chkShowPassword;
        private Label lblMessage;
        private Button btnLogin;
        private Button btnExit;
        private System.Windows.Forms.Timer tmrLockout;
    }
}
