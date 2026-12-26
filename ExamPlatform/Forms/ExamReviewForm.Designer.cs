#nullable disable

namespace ExamPlatform.Forms
{
    partial class ExamReviewForm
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
            DataGridViewCellStyle dgvReviewHeaderStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle dgvReviewCellStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle dgvReviewAltStyle = new DataGridViewCellStyle();
            dgvReview = new DataGridView();
            colReviewNo = new DataGridViewTextBoxColumn();
            colReviewQuestionText = new DataGridViewTextBoxColumn();
            colReviewQType = new DataGridViewTextBoxColumn();
            colReviewYourAnswer = new DataGridViewTextBoxColumn();
            colReviewCorrectAnswer = new DataGridViewTextBoxColumn();
            colReviewAwarded = new DataGridViewTextBoxColumn();
            colReviewMaxPoints = new DataGridViewTextBoxColumn();
            pnlBottom = new Panel();
            btnClose = new Button();
            pnlTop = new Panel();
            lblSummary = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvReview).BeginInit();
            SuspendLayout();
            // 
            // dgvReview
            // 
            dgvReview.Columns.AddRange(new DataGridViewColumn[] { colReviewNo, colReviewQuestionText, colReviewQType, colReviewYourAnswer, colReviewCorrectAnswer, colReviewAwarded, colReviewMaxPoints });
            dgvReview.AllowUserToAddRows = false;
            dgvReview.AllowUserToDeleteRows = false;
            dgvReview.ReadOnly = true;
            dgvReview.MultiSelect = false;
            dgvReview.RowHeadersVisible = false;
            dgvReview.AutoGenerateColumns = false;
            dgvReview.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReview.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReview.BackgroundColor = Color.White;
            dgvReview.BorderStyle = BorderStyle.None;
            dgvReview.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvReview.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvReview.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvReview.ColumnHeadersHeight = 38;
            dgvReview.EnableHeadersVisualStyles = false;
            dgvReview.GridColor = Color.FromArgb(229, 231, 235);
            dgvReview.RowTemplate.Height = 32;
            dgvReview.Dock = DockStyle.Fill;
            dgvReview.Name = "dgvReview";
            dgvReview.TabIndex = 0;
            dgvReviewHeaderStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgvReviewHeaderStyle.BackColor = Color.FromArgb(30, 41, 59);
            dgvReviewHeaderStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvReviewHeaderStyle.ForeColor = Color.White;
            dgvReviewHeaderStyle.Padding = new Padding(8, 0, 0, 0);
            dgvReviewHeaderStyle.SelectionBackColor = Color.FromArgb(30, 41, 59);
            dgvReviewHeaderStyle.SelectionForeColor = Color.White;
            dgvReviewHeaderStyle.WrapMode = DataGridViewTriState.False;
            dgvReview.ColumnHeadersDefaultCellStyle = dgvReviewHeaderStyle;
            dgvReviewCellStyle.BackColor = Color.White;
            dgvReviewCellStyle.Font = new Font("Segoe UI", 9.5F);
            dgvReviewCellStyle.ForeColor = Color.FromArgb(31, 41, 55);
            dgvReviewCellStyle.Padding = new Padding(8, 0, 0, 0);
            dgvReviewCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgvReviewCellStyle.SelectionForeColor = Color.FromArgb(17, 24, 39);
            dgvReviewAltStyle.BackColor = Color.FromArgb(249, 250, 251);
            dgvReviewAltStyle.Font = new Font("Segoe UI", 9.5F);
            dgvReviewAltStyle.ForeColor = Color.FromArgb(31, 41, 55);
            dgvReviewAltStyle.Padding = new Padding(8, 0, 0, 0);
            dgvReviewAltStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgvReviewAltStyle.SelectionForeColor = Color.FromArgb(17, 24, 39);
            dgvReview.DefaultCellStyle = dgvReviewCellStyle;
            dgvReview.AlternatingRowsDefaultCellStyle = dgvReviewAltStyle;
            // 
            // colReviewNo
            // 
            colReviewNo.DataPropertyName = "No";
            colReviewNo.HeaderText = "No";
            colReviewNo.Name = "colReviewNo";
            colReviewNo.ReadOnly = true;
            colReviewNo.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            colReviewNo.Width = 45;
            // 
            // colReviewQuestionText
            // 
            colReviewQuestionText.DataPropertyName = "QuestionText";
            colReviewQuestionText.HeaderText = "Question";
            colReviewQuestionText.Name = "colReviewQuestionText";
            colReviewQuestionText.ReadOnly = true;
            // 
            // colReviewQType
            // 
            colReviewQType.DataPropertyName = "QType";
            colReviewQType.HeaderText = "Type";
            colReviewQType.Name = "colReviewQType";
            colReviewQType.ReadOnly = true;
            colReviewQType.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            colReviewQType.Width = 60;
            // 
            // colReviewYourAnswer
            // 
            colReviewYourAnswer.DataPropertyName = "YourAnswer";
            colReviewYourAnswer.HeaderText = "Your answer";
            colReviewYourAnswer.Name = "colReviewYourAnswer";
            colReviewYourAnswer.ReadOnly = true;
            // 
            // colReviewCorrectAnswer
            // 
            colReviewCorrectAnswer.DataPropertyName = "CorrectAnswer";
            colReviewCorrectAnswer.HeaderText = "Correct answer";
            colReviewCorrectAnswer.Name = "colReviewCorrectAnswer";
            colReviewCorrectAnswer.ReadOnly = true;
            // 
            // colReviewAwarded
            // 
            colReviewAwarded.DataPropertyName = "Awarded";
            colReviewAwarded.HeaderText = "Points";
            colReviewAwarded.Name = "colReviewAwarded";
            colReviewAwarded.ReadOnly = true;
            colReviewAwarded.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            colReviewAwarded.Width = 70;
            // 
            // colReviewMaxPoints
            // 
            colReviewMaxPoints.DataPropertyName = "MaxPoints";
            colReviewMaxPoints.HeaderText = "Max";
            colReviewMaxPoints.Name = "colReviewMaxPoints";
            colReviewMaxPoints.ReadOnly = true;
            colReviewMaxPoints.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            colReviewMaxPoints.Width = 55;
            // 
            // pnlBottom
            // 
            pnlBottom.Dock = DockStyle.Bottom;
            pnlBottom.Height = 56;
            pnlBottom.Size = new Size(1000, 56);
            pnlBottom.BackColor = Color.FromArgb(243, 244, 246);
            pnlBottom.Name = "pnlBottom";
            pnlBottom.TabIndex = 1;
            // 
            // btnClose
            // 
            btnClose.Text = "Close";
            btnClose.Location = new Point(888, 11);
            btnClose.Size = new Size(100, 34);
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
            // pnlTop
            // 
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Height = 72;
            pnlTop.Size = new Size(1000, 72);
            pnlTop.BackColor = Color.FromArgb(30, 41, 59);
            pnlTop.Name = "pnlTop";
            pnlTop.TabIndex = 2;
            // 
            // lblSummary
            // 
            lblSummary.AutoSize = false;
            lblSummary.Location = new Point(20, 10);
            lblSummary.Size = new Size(960, 52);
            lblSummary.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblSummary.ForeColor = Color.White;
            lblSummary.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblSummary.Text = "";
            lblSummary.Name = "lblSummary";
            lblSummary.TabIndex = 0;
            // 
            // ExamReviewForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Font = new Font("Segoe UI", 9F);
            ClientSize = new Size(1000, 600);
            StartPosition = FormStartPosition.CenterParent;
            Text = "Exam review";
            AcceptButton = btnClose;
            Name = "ExamReviewForm";
            Controls.Add(dgvReview);
            Controls.Add(pnlBottom);
            pnlBottom.Controls.Add(btnClose);
            Controls.Add(pnlTop);
            pnlTop.Controls.Add(lblSummary);
            ((System.ComponentModel.ISupportInitialize)dgvReview).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvReview;
        private DataGridViewTextBoxColumn colReviewNo;
        private DataGridViewTextBoxColumn colReviewQuestionText;
        private DataGridViewTextBoxColumn colReviewQType;
        private DataGridViewTextBoxColumn colReviewYourAnswer;
        private DataGridViewTextBoxColumn colReviewCorrectAnswer;
        private DataGridViewTextBoxColumn colReviewAwarded;
        private DataGridViewTextBoxColumn colReviewMaxPoints;
        private Panel pnlBottom;
        private Button btnClose;
        private Panel pnlTop;
        private Label lblSummary;
    }
}
