#nullable disable

namespace ExamPlatform.Forms
{
    partial class ChangePasswordForm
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
            lblCurrent = new Label();
            txtCurrent = new TextBox();
            lblNew = new Label();
            txtNew = new TextBox();
            lblConfirm = new Label();
            txtConfirm = new TextBox();
            lblPolicy = new Label();
            SuspendLayout();
            // 
            // lblCurrent
            // 
            lblCurrent.Text = "Current password";
            lblCurrent.Location = new Point(12, 12);
            lblCurrent.AutoSize = true;
            lblCurrent.ForeColor = Color.FromArgb(75, 85, 99);
            lblCurrent.Name = "lblCurrent";
            lblCurrent.TabIndex = 0;
            // 
            // txtCurrent
            // 
            txtCurrent.Location = new Point(12, 32);
            txtCurrent.Size = new Size(316, 23);
            txtCurrent.UseSystemPasswordChar = true;
            txtCurrent.MaxLength = 100;
            txtCurrent.Name = "txtCurrent";
            txtCurrent.TabIndex = 1;
            // 
            // lblNew
            // 
            lblNew.Text = "New password";
            lblNew.Location = new Point(12, 70);
            lblNew.AutoSize = true;
            lblNew.ForeColor = Color.FromArgb(75, 85, 99);
            lblNew.Name = "lblNew";
            lblNew.TabIndex = 2;
            // 
            // txtNew
            // 
            txtNew.Location = new Point(12, 90);
            txtNew.Size = new Size(316, 23);
            txtNew.UseSystemPasswordChar = true;
            txtNew.MaxLength = 100;
            txtNew.Name = "txtNew";
            txtNew.TabIndex = 3;
            // 
            // lblConfirm
            // 
            lblConfirm.Text = "Confirm new password";
            lblConfirm.Location = new Point(12, 128);
            lblConfirm.AutoSize = true;
            lblConfirm.ForeColor = Color.FromArgb(75, 85, 99);
            lblConfirm.Name = "lblConfirm";
            lblConfirm.TabIndex = 4;
            // 
            // txtConfirm
            // 
            txtConfirm.Location = new Point(12, 148);
            txtConfirm.Size = new Size(316, 23);
            txtConfirm.UseSystemPasswordChar = true;
            txtConfirm.MaxLength = 100;
            txtConfirm.Name = "txtConfirm";
            txtConfirm.TabIndex = 5;
            // 
            // lblPolicy
            // 
            lblPolicy.Text = "At least 8 characters, with letters and digits.";
            lblPolicy.Location = new Point(12, 182);
            lblPolicy.ForeColor = Color.FromArgb(107, 114, 128);
            lblPolicy.AutoSize = true;
            lblPolicy.Name = "lblPolicy";
            lblPolicy.TabIndex = 6;
            // 
            // ChangePasswordForm
            // 
            ClientSize = new Size(340, 264);
            Text = "Change password";
            Name = "ChangePasswordForm";
            pnlContent.Controls.Add(lblCurrent);
            pnlContent.Controls.Add(txtCurrent);
            pnlContent.Controls.Add(lblNew);
            pnlContent.Controls.Add(txtNew);
            pnlContent.Controls.Add(lblConfirm);
            pnlContent.Controls.Add(txtConfirm);
            pnlContent.Controls.Add(lblPolicy);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCurrent;
        private TextBox txtCurrent;
        private Label lblNew;
        private TextBox txtNew;
        private Label lblConfirm;
        private TextBox txtConfirm;
        private Label lblPolicy;
    }
}
