#nullable disable

namespace ExamPlatform.Forms
{
    partial class DashboardBase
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
            tabMain = new TabControl();
            pnlHeader = new Panel();
            lblWelcome = new Label();
            btnChangePassword = new Button();
            btnLogout = new Button();
            menuMain = new MenuStrip();
            mnuAbout = new ToolStripMenuItem();
            mnuDeveloper = new ToolStripMenuItem();
            mnuTechnology = new ToolStripMenuItem();
            menuMain.SuspendLayout();
            SuspendLayout();
            // 
            // tabMain
            // 
            tabMain.Dock = DockStyle.Fill;
            tabMain.DrawMode = TabDrawMode.OwnerDrawFixed;
            tabMain.ItemSize = new Size(160, 40);
            tabMain.SizeMode = TabSizeMode.Fixed;
            tabMain.Padding = new Point(16, 6);
            tabMain.Font = new Font("Segoe UI", 10F);
            tabMain.Name = "tabMain";
            tabMain.TabIndex = 0;
            tabMain.SelectedIndexChanged += tabMain_SelectedIndexChanged;
            tabMain.DrawItem += tabMain_DrawItem;
            // 
            // pnlHeader
            // 
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Height = 64;
            pnlHeader.Size = new Size(1100, 64);
            pnlHeader.BackColor = Color.FromArgb(30, 41, 59);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.TabIndex = 1;
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = false;
            lblWelcome.Location = new Point(20, 16);
            lblWelcome.Size = new Size(560, 32);
            lblWelcome.ForeColor = Color.White;
            lblWelcome.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblWelcome.TextAlign = ContentAlignment.MiddleLeft;
            lblWelcome.Text = "";
            lblWelcome.Name = "lblWelcome";
            lblWelcome.TabIndex = 0;
            // 
            // btnChangePassword
            // 
            btnChangePassword.Text = "Change password";
            btnChangePassword.Location = new Point(836, 15);
            btnChangePassword.Size = new Size(136, 34);
            btnChangePassword.FlatStyle = FlatStyle.Flat;
            btnChangePassword.BackColor = Color.FromArgb(51, 65, 85);
            btnChangePassword.ForeColor = Color.FromArgb(255, 255, 255);
            btnChangePassword.Cursor = Cursors.Hand;
            btnChangePassword.Font = new Font("Segoe UI", 9F);
            btnChangePassword.UseVisualStyleBackColor = false;
            btnChangePassword.FlatAppearance.BorderSize = 0;
            btnChangePassword.FlatAppearance.MouseOverBackColor = Color.FromArgb(71, 85, 105);
            btnChangePassword.FlatAppearance.MouseDownBackColor = Color.FromArgb(100, 116, 139);
            btnChangePassword.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnChangePassword.Name = "btnChangePassword";
            btnChangePassword.TabIndex = 1;
            btnChangePassword.Click += btnChangePassword_Click;
            // 
            // btnLogout
            // 
            btnLogout.Text = "Log out";
            btnLogout.Location = new Point(980, 15);
            btnLogout.Size = new Size(100, 34);
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.BackColor = Color.FromArgb(51, 65, 85);
            btnLogout.ForeColor = Color.FromArgb(255, 255, 255);
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.Font = new Font("Segoe UI", 9F);
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatAppearance.MouseOverBackColor = Color.FromArgb(71, 85, 105);
            btnLogout.FlatAppearance.MouseDownBackColor = Color.FromArgb(100, 116, 139);
            btnLogout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLogout.Name = "btnLogout";
            btnLogout.TabIndex = 2;
            btnLogout.Click += btnLogout_Click;
            // 
            // menuMain
            // 
            menuMain.Items.AddRange(new ToolStripItem[] { mnuAbout });
            menuMain.BackColor = Color.White;
            menuMain.ForeColor = Color.FromArgb(31, 41, 55);
            menuMain.Location = new Point(0, 0);
            menuMain.Size = new Size(1100, 24);
            menuMain.Text = "menuMain";
            menuMain.Name = "menuMain";
            menuMain.TabIndex = 2;
            // 
            // mnuAbout
            // 
            mnuAbout.DropDownItems.AddRange(new ToolStripItem[] { mnuDeveloper, mnuTechnology });
            mnuAbout.Text = "&About";
            mnuAbout.Name = "mnuAbout";
            // 
            // mnuDeveloper
            // 
            mnuDeveloper.Text = "&Developer";
            mnuDeveloper.ShortcutKeys = Keys.Control | Keys.Shift | Keys.D;
            mnuDeveloper.Name = "mnuDeveloper";
            mnuDeveloper.Click += mnuDeveloper_Click;
            // 
            // mnuTechnology
            // 
            mnuTechnology.Text = "&Technology";
            mnuTechnology.ShortcutKeys = Keys.Control | Keys.Shift | Keys.T;
            mnuTechnology.Name = "mnuTechnology";
            mnuTechnology.Click += mnuTechnology_Click;
            // 
            // DashboardBase
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Font = new Font("Segoe UI", 9F);
            ClientSize = new Size(1100, 700);
            MinimumSize = new Size(900, 600);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(243, 244, 246);
            Text = "ExamPlatform";
            MainMenuStrip = menuMain;
            Name = "DashboardBase";
            Controls.Add(tabMain);
            Controls.Add(pnlHeader);
            pnlHeader.Controls.Add(lblWelcome);
            pnlHeader.Controls.Add(btnChangePassword);
            pnlHeader.Controls.Add(btnLogout);
            Controls.Add(menuMain);
            menuMain.ResumeLayout(false);
            menuMain.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        protected TabControl tabMain;
        private Panel pnlHeader;
        private Label lblWelcome;
        private Button btnChangePassword;
        private Button btnLogout;
        protected MenuStrip menuMain;
        protected ToolStripMenuItem mnuAbout;
        protected ToolStripMenuItem mnuDeveloper;
        protected ToolStripMenuItem mnuTechnology;
    }
}
