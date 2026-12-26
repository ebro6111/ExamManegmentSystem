#nullable disable

namespace ExamPlatform.Forms
{
    partial class ExamForm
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
            pnlQuestion = new Panel();
            pnlAnswer = new FlowLayoutPanel();
            txtQuestionText = new RichTextBox();
            lblQuestionNo = new Label();
            flpNav = new FlowLayoutPanel();
            pnlBottom = new Panel();
            btnPrev = new Button();
            btnNext = new Button();
            btnSubmit = new Button();
            pnlTop = new Panel();
            lblExamTitle = new Label();
            lblTimer = new Label();
            tmrExam = new System.Windows.Forms.Timer(components);
            tmrAutoSave = new System.Windows.Forms.Timer(components);
            SuspendLayout();
            // 
            // pnlQuestion
            // 
            pnlQuestion.Dock = DockStyle.Fill;
            pnlQuestion.Padding = new Padding(20);
            pnlQuestion.BackColor = Color.White;
            pnlQuestion.Name = "pnlQuestion";
            pnlQuestion.TabIndex = 0;
            // 
            // pnlAnswer
            // 
            pnlAnswer.Dock = DockStyle.Fill;
            pnlAnswer.AutoScroll = true;
            pnlAnswer.FlowDirection = FlowDirection.TopDown;
            pnlAnswer.WrapContents = false;
            pnlAnswer.Padding = new Padding(4);
            pnlAnswer.Name = "pnlAnswer";
            pnlAnswer.TabIndex = 0;
            pnlAnswer.Resize += pnlAnswer_Resize;
            // 
            // txtQuestionText
            // 
            txtQuestionText.Dock = DockStyle.Top;
            txtQuestionText.Height = 130;
            txtQuestionText.ReadOnly = true;
            txtQuestionText.ScrollBars = RichTextBoxScrollBars.Vertical;
            txtQuestionText.BackColor = Color.White;
            txtQuestionText.BorderStyle = BorderStyle.None;
            txtQuestionText.ForeColor = Color.FromArgb(31, 41, 55);
            txtQuestionText.Font = new Font("Segoe UI", 13F);
            txtQuestionText.TabStop = false;
            txtQuestionText.DetectUrls = false;
            txtQuestionText.Cursor = Cursors.Default;
            txtQuestionText.Name = "txtQuestionText";
            txtQuestionText.TabIndex = 1;
            // 
            // lblQuestionNo
            // 
            lblQuestionNo.Dock = DockStyle.Top;
            lblQuestionNo.AutoSize = false;
            lblQuestionNo.Height = 38;
            lblQuestionNo.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblQuestionNo.ForeColor = Color.FromArgb(37, 99, 235);
            lblQuestionNo.TextAlign = ContentAlignment.MiddleLeft;
            lblQuestionNo.Text = "";
            lblQuestionNo.Name = "lblQuestionNo";
            lblQuestionNo.TabIndex = 2;
            // 
            // flpNav
            // 
            flpNav.Dock = DockStyle.Left;
            flpNav.Width = 200;
            flpNav.AutoScroll = true;
            flpNav.Padding = new Padding(10);
            flpNav.BackColor = Color.FromArgb(249, 250, 251);
            flpNav.Name = "flpNav";
            flpNav.TabIndex = 1;
            // 
            // pnlBottom
            // 
            pnlBottom.Dock = DockStyle.Bottom;
            pnlBottom.Height = 68;
            pnlBottom.Size = new Size(1100, 68);
            pnlBottom.BackColor = Color.FromArgb(243, 244, 246);
            pnlBottom.Name = "pnlBottom";
            pnlBottom.TabIndex = 2;
            // 
            // btnPrev
            // 
            btnPrev.Text = "< Previous";
            btnPrev.Location = new Point(20, 14);
            btnPrev.Size = new Size(120, 40);
            btnPrev.FlatStyle = FlatStyle.Flat;
            btnPrev.BackColor = Color.FromArgb(255, 255, 255);
            btnPrev.ForeColor = Color.FromArgb(31, 41, 55);
            btnPrev.Cursor = Cursors.Hand;
            btnPrev.Font = new Font("Segoe UI", 9F);
            btnPrev.UseVisualStyleBackColor = false;
            btnPrev.FlatAppearance.BorderSize = 1;
            btnPrev.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnPrev.FlatAppearance.MouseOverBackColor = Color.FromArgb(243, 244, 246);
            btnPrev.FlatAppearance.MouseDownBackColor = Color.FromArgb(229, 231, 235);
            btnPrev.Name = "btnPrev";
            btnPrev.TabIndex = 0;
            btnPrev.Click += btnPrev_Click;
            // 
            // btnNext
            // 
            btnNext.Text = "Next >";
            btnNext.Location = new Point(148, 14);
            btnNext.Size = new Size(120, 40);
            btnNext.FlatStyle = FlatStyle.Flat;
            btnNext.BackColor = Color.FromArgb(37, 99, 235);
            btnNext.ForeColor = Color.FromArgb(255, 255, 255);
            btnNext.Cursor = Cursors.Hand;
            btnNext.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnNext.UseVisualStyleBackColor = false;
            btnNext.FlatAppearance.BorderSize = 0;
            btnNext.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            btnNext.FlatAppearance.MouseDownBackColor = Color.FromArgb(30, 64, 175);
            btnNext.Name = "btnNext";
            btnNext.TabIndex = 1;
            btnNext.Click += btnNext_Click;
            // 
            // btnSubmit
            // 
            btnSubmit.Text = "Submit exam";
            btnSubmit.Location = new Point(950, 14);
            btnSubmit.Size = new Size(134, 40);
            btnSubmit.FlatStyle = FlatStyle.Flat;
            btnSubmit.BackColor = Color.FromArgb(22, 163, 74);
            btnSubmit.ForeColor = Color.FromArgb(255, 255, 255);
            btnSubmit.Cursor = Cursors.Hand;
            btnSubmit.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSubmit.UseVisualStyleBackColor = false;
            btnSubmit.FlatAppearance.BorderSize = 0;
            btnSubmit.FlatAppearance.MouseOverBackColor = Color.FromArgb(21, 128, 61);
            btnSubmit.FlatAppearance.MouseDownBackColor = Color.FromArgb(22, 101, 52);
            btnSubmit.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSubmit.Name = "btnSubmit";
            btnSubmit.TabIndex = 2;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // pnlTop
            // 
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Height = 68;
            pnlTop.Size = new Size(1100, 68);
            pnlTop.BackColor = Color.FromArgb(30, 41, 59);
            pnlTop.Name = "pnlTop";
            pnlTop.TabIndex = 3;
            // 
            // lblExamTitle
            // 
            lblExamTitle.AutoSize = true;
            lblExamTitle.Location = new Point(20, 20);
            lblExamTitle.ForeColor = Color.White;
            lblExamTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblExamTitle.Text = "Exam";
            lblExamTitle.Name = "lblExamTitle";
            lblExamTitle.TabIndex = 0;
            // 
            // lblTimer
            // 
            lblTimer.AutoSize = false;
            lblTimer.Location = new Point(940, 14);
            lblTimer.Size = new Size(144, 40);
            lblTimer.ForeColor = Color.White;
            lblTimer.BackColor = Color.FromArgb(51, 65, 85);
            lblTimer.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTimer.TextAlign = ContentAlignment.MiddleCenter;
            lblTimer.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTimer.Text = "00:00";
            lblTimer.Name = "lblTimer";
            lblTimer.TabIndex = 1;
            // 
            // tmrExam
            // 
            tmrExam.Interval = 1000;
            tmrExam.Tick += tmrExam_Tick;
            // 
            // tmrAutoSave
            // 
            tmrAutoSave.Interval = 30000;
            tmrAutoSave.Tick += tmrAutoSave_Tick;
            // 
            // ExamForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Font = new Font("Segoe UI", 9F);
            ClientSize = new Size(1100, 700);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.White;
            Text = "Exam";
            Load += ExamForm_Load;
            FormClosing += ExamForm_FormClosing;
            FormClosed += ExamForm_FormClosed;
            Name = "ExamForm";
            Controls.Add(pnlQuestion);
            pnlQuestion.Controls.Add(pnlAnswer);
            pnlQuestion.Controls.Add(txtQuestionText);
            pnlQuestion.Controls.Add(lblQuestionNo);
            Controls.Add(flpNav);
            Controls.Add(pnlBottom);
            pnlBottom.Controls.Add(btnPrev);
            pnlBottom.Controls.Add(btnNext);
            pnlBottom.Controls.Add(btnSubmit);
            Controls.Add(pnlTop);
            pnlTop.Controls.Add(lblExamTitle);
            pnlTop.Controls.Add(lblTimer);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlQuestion;
        private FlowLayoutPanel pnlAnswer;
        private RichTextBox txtQuestionText;
        private Label lblQuestionNo;
        private FlowLayoutPanel flpNav;
        private Panel pnlBottom;
        private Button btnPrev;
        private Button btnNext;
        private Button btnSubmit;
        private Panel pnlTop;
        private Label lblExamTitle;
        private Label lblTimer;
        private System.Windows.Forms.Timer tmrExam;
        private System.Windows.Forms.Timer tmrAutoSave;
    }
}
