#nullable disable

namespace ExamPlatform.Forms
{
    partial class DeveloperForm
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
            pnlBody = new Panel();
            pnlBottom = new Panel();
            pnlHeader = new Panel();
            lblHeader = new Label();
            lblSubtitle = new Label();
            lblTeam = new Label();
            pnlCard1 = new Panel();
            lblAvatar1 = new Label();
            lblName1 = new Label();
            lblId1 = new Label();
            pnlCard2 = new Panel();
            lblAvatar2 = new Label();
            lblName2 = new Label();
            lblId2 = new Label();
            btnClose = new Button();
            SuspendLayout();
            // 
            // pnlBody
            // 
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.BackColor = Color.FromArgb(243, 244, 246);
            pnlBody.Name = "pnlBody";
            pnlBody.TabIndex = 0;
            // 
            // pnlBottom
            // 
            pnlBottom.Dock = DockStyle.Bottom;
            pnlBottom.Height = 56;
            pnlBottom.Size = new Size(460, 56);
            pnlBottom.BackColor = Color.FromArgb(243, 244, 246);
            pnlBottom.Name = "pnlBottom";
            pnlBottom.TabIndex = 1;
            // 
            // pnlHeader
            // 
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Height = 84;
            pnlHeader.BackColor = Color.FromArgb(30, 41, 59);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.TabIndex = 2;
            // 
            // lblHeader
            // 
            lblHeader.AutoSize = true;
            lblHeader.Location = new Point(24, 16);
            lblHeader.ForeColor = Color.White;
            lblHeader.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblHeader.Text = "Developer";
            lblHeader.Name = "lblHeader";
            lblHeader.TabIndex = 0;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Location = new Point(26, 50);
            lblSubtitle.ForeColor = Color.FromArgb(148, 163, 184);
            lblSubtitle.Font = new Font("Segoe UI", 10F);
            lblSubtitle.Text = "ExamPlatform - development team";
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.TabIndex = 1;
            // 
            // lblTeam
            // 
            lblTeam.AutoSize = true;
            lblTeam.Location = new Point(24, 16);
            lblTeam.ForeColor = Color.FromArgb(107, 114, 128);
            lblTeam.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTeam.Text = "TEAM MEMBERS";
            lblTeam.Name = "lblTeam";
            lblTeam.TabIndex = 0;
            // 
            // pnlCard1
            // 
            pnlCard1.Location = new Point(24, 44);
            pnlCard1.Size = new Size(412, 84);
            pnlCard1.BackColor = Color.White;
            pnlCard1.Name = "pnlCard1";
            pnlCard1.TabIndex = 1;
            // 
            // lblAvatar1
            // 
            lblAvatar1.AutoSize = false;
            lblAvatar1.Location = new Point(16, 14);
            lblAvatar1.Size = new Size(56, 56);
            lblAvatar1.BackColor = Color.FromArgb(37, 99, 235);
            lblAvatar1.ForeColor = Color.White;
            lblAvatar1.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblAvatar1.TextAlign = ContentAlignment.MiddleCenter;
            lblAvatar1.Text = "EM";
            lblAvatar1.Name = "lblAvatar1";
            lblAvatar1.TabIndex = 0;
            // 
            // lblName1
            // 
            lblName1.AutoSize = true;
            lblName1.Location = new Point(88, 16);
            lblName1.ForeColor = Color.FromArgb(31, 41, 55);
            lblName1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblName1.Text = "Ebrahim Muhye Seid";
            lblName1.Name = "lblName1";
            lblName1.TabIndex = 1;
            // 
            // lblId1
            // 
            lblId1.AutoSize = true;
            lblId1.Location = new Point(88, 46);
            lblId1.ForeColor = Color.FromArgb(107, 114, 128);
            lblId1.Font = new Font("Segoe UI", 10F);
            lblId1.Text = "ID: 0619/16";
            lblId1.Name = "lblId1";
            lblId1.TabIndex = 2;
            // 
            // pnlCard2
            // 
            pnlCard2.Location = new Point(24, 144);
            pnlCard2.Size = new Size(412, 84);
            pnlCard2.BackColor = Color.White;
            pnlCard2.Name = "pnlCard2";
            pnlCard2.TabIndex = 2;
            // 
            // lblAvatar2
            // 
            lblAvatar2.AutoSize = false;
            lblAvatar2.Location = new Point(16, 14);
            lblAvatar2.Size = new Size(56, 56);
            lblAvatar2.BackColor = Color.FromArgb(13, 148, 136);
            lblAvatar2.ForeColor = Color.White;
            lblAvatar2.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblAvatar2.TextAlign = ContentAlignment.MiddleCenter;
            lblAvatar2.Text = "AG";
            lblAvatar2.Name = "lblAvatar2";
            lblAvatar2.TabIndex = 0;
            // 
            // lblName2
            // 
            lblName2.AutoSize = true;
            lblName2.Location = new Point(88, 16);
            lblName2.ForeColor = Color.FromArgb(31, 41, 55);
            lblName2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblName2.Text = "Amanuel G/Michael";
            lblName2.Name = "lblName2";
            lblName2.TabIndex = 1;
            // 
            // lblId2
            // 
            lblId2.AutoSize = true;
            lblId2.Location = new Point(88, 46);
            lblId2.ForeColor = Color.FromArgb(107, 114, 128);
            lblId2.Font = new Font("Segoe UI", 10F);
            lblId2.Text = "ID: 0211/16";
            lblId2.Name = "lblId2";
            lblId2.TabIndex = 2;
            // 
            // btnClose
            // 
            btnClose.Text = "&Close";
            btnClose.Location = new Point(354, 11);
            btnClose.Size = new Size(92, 34);
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.BackColor = Color.FromArgb(37, 99, 235);
            btnClose.ForeColor = Color.FromArgb(255, 255, 255);
            btnClose.Cursor = Cursors.Hand;
            btnClose.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnClose.UseVisualStyleBackColor = false;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            btnClose.FlatAppearance.MouseDownBackColor = Color.FromArgb(30, 64, 175);
            btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClose.DialogResult = DialogResult.OK;
            btnClose.Name = "btnClose";
            btnClose.TabIndex = 0;
            // 
            // DeveloperForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Font = new Font("Segoe UI", 9F);
            AcceptButton = btnClose;
            CancelButton = btnClose;
            ClientSize = new Size(460, 392);
            BackColor = Color.FromArgb(243, 244, 246);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "About - Developer";
            Name = "DeveloperForm";
            Controls.Add(pnlBody);
            Controls.Add(pnlBottom);
            Controls.Add(pnlHeader);
            pnlHeader.Controls.Add(lblHeader);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlBody.Controls.Add(lblTeam);
            pnlBody.Controls.Add(pnlCard1);
            pnlCard1.Controls.Add(lblAvatar1);
            pnlCard1.Controls.Add(lblName1);
            pnlCard1.Controls.Add(lblId1);
            pnlBody.Controls.Add(pnlCard2);
            pnlCard2.Controls.Add(lblAvatar2);
            pnlCard2.Controls.Add(lblName2);
            pnlCard2.Controls.Add(lblId2);
            pnlBottom.Controls.Add(btnClose);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlBody;
        private Panel pnlBottom;
        private Panel pnlHeader;
        private Label lblHeader;
        private Label lblSubtitle;
        private Label lblTeam;
        private Panel pnlCard1;
        private Label lblAvatar1;
        private Label lblName1;
        private Label lblId1;
        private Panel pnlCard2;
        private Label lblAvatar2;
        private Label lblName2;
        private Label lblId2;
        private Button btnClose;
    }
}
