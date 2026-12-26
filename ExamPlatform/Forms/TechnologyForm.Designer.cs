#nullable disable

namespace ExamPlatform.Forms
{
    partial class TechnologyForm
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
            lvTech = new ListView();
            colTechName = new ColumnHeader();
            colTechVersion = new ColumnHeader();
            colTechUse = new ColumnHeader();
            pnlSummary = new Panel();
            txtSummary = new TextBox();
            pnlBottom = new Panel();
            pnlHeader = new Panel();
            lblHeader = new Label();
            lblSubtitle = new Label();
            btnClose = new Button();
            SuspendLayout();
            // 
            // lvTech
            // 
            lvTech.Columns.AddRange(new ColumnHeader[] { colTechName, colTechVersion, colTechUse });
            lvTech.Dock = DockStyle.Fill;
            lvTech.View = View.Details;
            lvTech.FullRowSelect = true;
            lvTech.GridLines = false;
            lvTech.HideSelection = false;
            lvTech.MultiSelect = false;
            lvTech.UseCompatibleStateImageBehavior = false;
            lvTech.BorderStyle = BorderStyle.None;
            lvTech.Font = new Font("Segoe UI", 9.5F);
            lvTech.ForeColor = Color.FromArgb(31, 41, 55);
            lvTech.Name = "lvTech";
            lvTech.TabIndex = 0;
            // 
            // colTechName
            // 
            colTechName.Text = "Technology";
            colTechName.Width = 220;
            colTechName.Name = "colTechName";
            // 
            // colTechVersion
            // 
            colTechVersion.Text = "Version";
            colTechVersion.Width = 70;
            colTechVersion.Name = "colTechVersion";
            // 
            // colTechUse
            // 
            colTechUse.Text = "Used for";
            colTechUse.Width = 410;
            colTechUse.Name = "colTechUse";
            // 
            // pnlSummary
            // 
            pnlSummary.Dock = DockStyle.Bottom;
            pnlSummary.Height = 150;
            pnlSummary.Padding = new Padding(18, 12, 18, 12);
            pnlSummary.BackColor = Color.FromArgb(249, 250, 251);
            pnlSummary.Name = "pnlSummary";
            pnlSummary.TabIndex = 1;
            // 
            // txtSummary
            // 
            txtSummary.Dock = DockStyle.Fill;
            txtSummary.Multiline = true;
            txtSummary.ReadOnly = true;
            txtSummary.ScrollBars = ScrollBars.Vertical;
            txtSummary.BackColor = Color.FromArgb(249, 250, 251);
            txtSummary.BorderStyle = BorderStyle.None;
            txtSummary.ForeColor = Color.FromArgb(55, 65, 81);
            txtSummary.Font = new Font("Segoe UI", 9.5F);
            txtSummary.Text = "";
            txtSummary.Name = "txtSummary";
            txtSummary.TabIndex = 0;
            // 
            // pnlBottom
            // 
            pnlBottom.Dock = DockStyle.Bottom;
            pnlBottom.Height = 56;
            pnlBottom.Size = new Size(720, 56);
            pnlBottom.BackColor = Color.FromArgb(243, 244, 246);
            pnlBottom.Name = "pnlBottom";
            pnlBottom.TabIndex = 2;
            // 
            // pnlHeader
            // 
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Height = 84;
            pnlHeader.BackColor = Color.FromArgb(30, 41, 59);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.TabIndex = 3;
            // 
            // lblHeader
            // 
            lblHeader.AutoSize = true;
            lblHeader.Location = new Point(24, 16);
            lblHeader.ForeColor = Color.White;
            lblHeader.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblHeader.Text = "Technology";
            lblHeader.Name = "lblHeader";
            lblHeader.TabIndex = 0;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Location = new Point(26, 50);
            lblSubtitle.ForeColor = Color.FromArgb(148, 163, 184);
            lblSubtitle.Font = new Font("Segoe UI", 10F);
            lblSubtitle.Text = "Detected from this build and its configuration";
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.TabIndex = 1;
            // 
            // btnClose
            // 
            btnClose.Text = "&Close";
            btnClose.Location = new Point(614, 11);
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
            // TechnologyForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Font = new Font("Segoe UI", 9F);
            AcceptButton = btnClose;
            CancelButton = btnClose;
            ClientSize = new Size(720, 520);
            BackColor = Color.White;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "About - Technology";
            Name = "TechnologyForm";
            Controls.Add(lvTech);
            Controls.Add(pnlSummary);
            pnlSummary.Controls.Add(txtSummary);
            Controls.Add(pnlBottom);
            Controls.Add(pnlHeader);
            pnlHeader.Controls.Add(lblHeader);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlBottom.Controls.Add(btnClose);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListView lvTech;
        private ColumnHeader colTechName;
        private ColumnHeader colTechVersion;
        private ColumnHeader colTechUse;
        private Panel pnlSummary;
        private TextBox txtSummary;
        private Panel pnlBottom;
        private Panel pnlHeader;
        private Label lblHeader;
        private Label lblSubtitle;
        private Button btnClose;
    }
}
