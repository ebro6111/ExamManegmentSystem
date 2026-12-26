#nullable disable

namespace ExamPlatform.Controls
{
    partial class AvailableExamsControl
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
            DataGridViewCellStyle dgvExamsHeaderStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle dgvExamsCellStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle dgvExamsAltStyle = new DataGridViewCellStyle();
            dgvExams = new DataGridView();
            colExamsExamId = new DataGridViewTextBoxColumn();
            colExamsExam = new DataGridViewTextBoxColumn();
            colExamsCourse = new DataGridViewTextBoxColumn();
            colExamsDuration = new DataGridViewTextBoxColumn();
            colExamsQuestions = new DataGridViewTextBoxColumn();
            colExamsStatus = new DataGridViewTextBoxColumn();
            pnlToolbar = new Panel();
            btnStart = new Button();
            btnRefresh = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvExams).BeginInit();
            SuspendLayout();
            // 
            // dgvExams
            // 
            dgvExams.Columns.AddRange(new DataGridViewColumn[] { colExamsExamId, colExamsExam, colExamsCourse, colExamsDuration, colExamsQuestions, colExamsStatus });
            dgvExams.AllowUserToAddRows = false;
            dgvExams.AllowUserToDeleteRows = false;
            dgvExams.ReadOnly = true;
            dgvExams.MultiSelect = false;
            dgvExams.RowHeadersVisible = false;
            dgvExams.AutoGenerateColumns = false;
            dgvExams.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvExams.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvExams.BackgroundColor = Color.White;
            dgvExams.BorderStyle = BorderStyle.None;
            dgvExams.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvExams.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvExams.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvExams.ColumnHeadersHeight = 38;
            dgvExams.EnableHeadersVisualStyles = false;
            dgvExams.GridColor = Color.FromArgb(229, 231, 235);
            dgvExams.RowTemplate.Height = 32;
            dgvExams.Dock = DockStyle.Fill;
            dgvExams.Name = "dgvExams";
            dgvExams.TabIndex = 0;
            dgvExamsHeaderStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgvExamsHeaderStyle.BackColor = Color.FromArgb(30, 41, 59);
            dgvExamsHeaderStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvExamsHeaderStyle.ForeColor = Color.White;
            dgvExamsHeaderStyle.Padding = new Padding(8, 0, 0, 0);
            dgvExamsHeaderStyle.SelectionBackColor = Color.FromArgb(30, 41, 59);
            dgvExamsHeaderStyle.SelectionForeColor = Color.White;
            dgvExamsHeaderStyle.WrapMode = DataGridViewTriState.False;
            dgvExams.ColumnHeadersDefaultCellStyle = dgvExamsHeaderStyle;
            dgvExamsCellStyle.BackColor = Color.White;
            dgvExamsCellStyle.Font = new Font("Segoe UI", 9.5F);
            dgvExamsCellStyle.ForeColor = Color.FromArgb(31, 41, 55);
            dgvExamsCellStyle.Padding = new Padding(8, 0, 0, 0);
            dgvExamsCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgvExamsCellStyle.SelectionForeColor = Color.FromArgb(17, 24, 39);
            dgvExamsAltStyle.BackColor = Color.FromArgb(249, 250, 251);
            dgvExamsAltStyle.Font = new Font("Segoe UI", 9.5F);
            dgvExamsAltStyle.ForeColor = Color.FromArgb(31, 41, 55);
            dgvExamsAltStyle.Padding = new Padding(8, 0, 0, 0);
            dgvExamsAltStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgvExamsAltStyle.SelectionForeColor = Color.FromArgb(17, 24, 39);
            dgvExams.DefaultCellStyle = dgvExamsCellStyle;
            dgvExams.AlternatingRowsDefaultCellStyle = dgvExamsAltStyle;
            // 
            // colExamsExamId
            // 
            colExamsExamId.DataPropertyName = "ExamId";
            colExamsExamId.HeaderText = "Id";
            colExamsExamId.Name = "colExamsExamId";
            colExamsExamId.ReadOnly = true;
            colExamsExamId.Visible = false;
            // 
            // colExamsExam
            // 
            colExamsExam.DataPropertyName = "Exam";
            colExamsExam.HeaderText = "Exam";
            colExamsExam.Name = "colExamsExam";
            colExamsExam.ReadOnly = true;
            // 
            // colExamsCourse
            // 
            colExamsCourse.DataPropertyName = "Course";
            colExamsCourse.HeaderText = "Course";
            colExamsCourse.Name = "colExamsCourse";
            colExamsCourse.ReadOnly = true;
            // 
            // colExamsDuration
            // 
            colExamsDuration.DataPropertyName = "Duration";
            colExamsDuration.HeaderText = "Minutes";
            colExamsDuration.Name = "colExamsDuration";
            colExamsDuration.ReadOnly = true;
            // 
            // colExamsQuestions
            // 
            colExamsQuestions.DataPropertyName = "Questions";
            colExamsQuestions.HeaderText = "Questions";
            colExamsQuestions.Name = "colExamsQuestions";
            colExamsQuestions.ReadOnly = true;
            // 
            // colExamsStatus
            // 
            colExamsStatus.DataPropertyName = "Status";
            colExamsStatus.HeaderText = "Status";
            colExamsStatus.Name = "colExamsStatus";
            colExamsStatus.ReadOnly = true;
            // 
            // pnlToolbar
            // 
            pnlToolbar.Dock = DockStyle.Top;
            pnlToolbar.Height = 54;
            pnlToolbar.BackColor = Color.FromArgb(249, 250, 251);
            pnlToolbar.Name = "pnlToolbar";
            pnlToolbar.TabIndex = 1;
            // 
            // btnStart
            // 
            btnStart.Text = "Start / Resume";
            btnStart.Location = new Point(12, 10);
            btnStart.Size = new Size(130, 34);
            btnStart.FlatStyle = FlatStyle.Flat;
            btnStart.BackColor = Color.FromArgb(22, 163, 74);
            btnStart.ForeColor = Color.FromArgb(255, 255, 255);
            btnStart.Cursor = Cursors.Hand;
            btnStart.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnStart.UseVisualStyleBackColor = false;
            btnStart.FlatAppearance.BorderSize = 0;
            btnStart.FlatAppearance.MouseOverBackColor = Color.FromArgb(21, 128, 61);
            btnStart.FlatAppearance.MouseDownBackColor = Color.FromArgb(22, 101, 52);
            btnStart.Name = "btnStart";
            btnStart.TabIndex = 0;
            btnStart.Click += btnStart_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Text = "Refresh";
            btnRefresh.Location = new Point(150, 10);
            btnRefresh.Size = new Size(80, 34);
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.BackColor = Color.FromArgb(255, 255, 255);
            btnRefresh.ForeColor = Color.FromArgb(31, 41, 55);
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.Font = new Font("Segoe UI", 9F);
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.FlatAppearance.BorderSize = 1;
            btnRefresh.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnRefresh.FlatAppearance.MouseOverBackColor = Color.FromArgb(243, 244, 246);
            btnRefresh.FlatAppearance.MouseDownBackColor = Color.FromArgb(229, 231, 235);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.TabIndex = 1;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // AvailableExamsControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Size = new Size(1000, 600);
            Name = "AvailableExamsControl";
            Controls.Add(dgvExams);
            Controls.Add(pnlToolbar);
            pnlToolbar.Controls.Add(btnStart);
            pnlToolbar.Controls.Add(btnRefresh);
            ((System.ComponentModel.ISupportInitialize)dgvExams).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvExams;
        private DataGridViewTextBoxColumn colExamsExamId;
        private DataGridViewTextBoxColumn colExamsExam;
        private DataGridViewTextBoxColumn colExamsCourse;
        private DataGridViewTextBoxColumn colExamsDuration;
        private DataGridViewTextBoxColumn colExamsQuestions;
        private DataGridViewTextBoxColumn colExamsStatus;
        private Panel pnlToolbar;
        private Button btnStart;
        private Button btnRefresh;
    }
}
