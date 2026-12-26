#nullable disable

namespace ExamPlatform.Helpers
{
    partial class DialogBase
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
            pnlContent = new Panel();
            pnlButtons = new Panel();
            btnOk = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // pnlContent
            // 
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Padding = new Padding(12);
            pnlContent.Location = new Point(0, 0);
            pnlContent.Size = new Size(400, 244);
            pnlContent.BackColor = Color.White;
            pnlContent.Name = "pnlContent";
            pnlContent.TabIndex = 0;
            // 
            // pnlButtons
            // 
            pnlButtons.Dock = DockStyle.Bottom;
            pnlButtons.Height = 56;
            pnlButtons.Location = new Point(0, 244);
            pnlButtons.Size = new Size(400, 56);
            pnlButtons.BackColor = Color.FromArgb(243, 244, 246);
            pnlButtons.Name = "pnlButtons";
            pnlButtons.TabIndex = 1;
            // 
            // btnOk
            // 
            btnOk.Text = "&Save";
            btnOk.Location = new Point(194, 11);
            btnOk.Size = new Size(92, 34);
            btnOk.FlatStyle = FlatStyle.Flat;
            btnOk.BackColor = Color.FromArgb(37, 99, 235);
            btnOk.ForeColor = Color.FromArgb(255, 255, 255);
            btnOk.Cursor = Cursors.Hand;
            btnOk.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnOk.UseVisualStyleBackColor = false;
            btnOk.FlatAppearance.BorderSize = 0;
            btnOk.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            btnOk.FlatAppearance.MouseDownBackColor = Color.FromArgb(30, 64, 175);
            btnOk.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnOk.Name = "btnOk";
            btnOk.TabIndex = 0;
            btnOk.Click += btnOk_Click;
            // 
            // btnCancel
            // 
            btnCancel.Text = "&Cancel";
            btnCancel.Location = new Point(294, 11);
            btnCancel.Size = new Size(92, 34);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.BackColor = Color.FromArgb(255, 255, 255);
            btnCancel.ForeColor = Color.FromArgb(31, 41, 55);
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.Font = new Font("Segoe UI", 9F);
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.FlatAppearance.BorderSize = 1;
            btnCancel.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnCancel.FlatAppearance.MouseOverBackColor = Color.FromArgb(243, 244, 246);
            btnCancel.FlatAppearance.MouseDownBackColor = Color.FromArgb(229, 231, 235);
            btnCancel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Name = "btnCancel";
            btnCancel.TabIndex = 1;
            // 
            // DialogBase
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Font = new Font("Segoe UI", 9F);
            AcceptButton = btnOk;
            CancelButton = btnCancel;
            ClientSize = new Size(400, 300);
            BackColor = Color.White;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Dialog";
            Name = "DialogBase";
            Controls.Add(pnlContent);
            Controls.Add(pnlButtons);
            pnlButtons.Controls.Add(btnOk);
            pnlButtons.Controls.Add(btnCancel);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        protected Panel pnlContent;
        private Panel pnlButtons;
        protected Button btnOk;
        protected Button btnCancel;
    }
}
