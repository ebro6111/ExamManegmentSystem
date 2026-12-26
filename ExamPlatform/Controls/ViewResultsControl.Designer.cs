#nullable disable

namespace ExamPlatform.Controls
{
    partial class ViewResultsControl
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
            DataGridViewCellStyle dgvResultsHeaderStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle dgvResultsCellStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle dgvResultsAltStyle = new DataGridViewCellStyle();
            dgvResults = new DataGridView();
            colResultsSessionId = new DataGridViewTextBoxColumn();
            colResultsStudent = new DataGridViewTextBoxColumn();
            colResultsCourse = new DataGridViewTextBoxColumn();
            colResultsExam = new DataGridViewTextBoxColumn();
            colResultsSubmitted = new DataGridViewTextBoxColumn();
            colResultsScore = new DataGridViewTextBoxColumn();
            colResultsMaxScore = new DataGridViewTextBoxColumn();
            colResultsStatus = new DataGridViewTextBoxColumn();
            pnlToolbar = new Panel();
            btnReview = new Button();
            btnExport = new Button();
            btnRefresh = new Button();
            sfdCsv = new SaveFileDialog();
            ((System.ComponentModel.ISupportInitialize)dgvResults).BeginInit();
            SuspendLayout();
            // 
            // dgvResults
            // 
            dgvResults.Columns.AddRange(new DataGridViewColumn[] { colResultsSessionId, colResultsStudent, colResultsCourse, colResultsExam, colResultsSubmitted, colResultsScore, colResultsMaxScore, colResultsStatus });
            dgvResults.AllowUserToAddRows = false;
            dgvResults.AllowUserToDeleteRows = false;
            dgvResults.ReadOnly = true;
            dgvResults.MultiSelect = false;
            dgvResults.RowHeadersVisible = false;
            dgvResults.AutoGenerateColumns = false;
            dgvResults.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvResults.BackgroundColor = Color.White;
            dgvResults.BorderStyle = BorderStyle.None;
            dgvResults.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvResults.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvResults.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvResults.ColumnHeadersHeight = 38;
            dgvResults.EnableHeadersVisualStyles = false;
            dgvResults.GridColor = Color.FromArgb(229, 231, 235);
            dgvResults.RowTemplate.Height = 32;
            dgvResults.Dock = DockStyle.Fill;
            dgvResults.Name = "dgvResults";
            dgvResults.TabIndex = 0;
            dgvResultsHeaderStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgvResultsHeaderStyle.BackColor = Color.FromArgb(30, 41, 59);
            dgvResultsHeaderStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvResultsHeaderStyle.ForeColor = Color.White;
            dgvResultsHeaderStyle.Padding = new Padding(8, 0, 0, 0);
            dgvResultsHeaderStyle.SelectionBackColor = Color.FromArgb(30, 41, 59);
            dgvResultsHeaderStyle.SelectionForeColor = Color.White;
            dgvResultsHeaderStyle.WrapMode = DataGridViewTriState.False;
            dgvResults.ColumnHeadersDefaultCellStyle = dgvResultsHeaderStyle;
            dgvResultsCellStyle.BackColor = Color.White;
            dgvResultsCellStyle.Font = new Font("Segoe UI", 9.5F);
            dgvResultsCellStyle.ForeColor = Color.FromArgb(31, 41, 55);
            dgvResultsCellStyle.Padding = new Padding(8, 0, 0, 0);
            dgvResultsCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgvResultsCellStyle.SelectionForeColor = Color.FromArgb(17, 24, 39);
            dgvResultsAltStyle.BackColor = Color.FromArgb(249, 250, 251);
            dgvResultsAltStyle.Font = new Font("Segoe UI", 9.5F);
            dgvResultsAltStyle.ForeColor = Color.FromArgb(31, 41, 55);
            dgvResultsAltStyle.Padding = new Padding(8, 0, 0, 0);
            dgvResultsAltStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgvResultsAltStyle.SelectionForeColor = Color.FromArgb(17, 24, 39);
            dgvResults.DefaultCellStyle = dgvResultsCellStyle;
            dgvResults.AlternatingRowsDefaultCellStyle = dgvResultsAltStyle;
            // 
            // colResultsSessionId
            // 
            colResultsSessionId.DataPropertyName = "SessionId";
            colResultsSessionId.HeaderText = "Id";
            colResultsSessionId.Name = "colResultsSessionId";
            colResultsSessionId.ReadOnly = true;
            colResultsSessionId.Visible = false;
            // 
            // colResultsStudent
            // 
            colResultsStudent.DataPropertyName = "Student";
            colResultsStudent.HeaderText = "Student";
            colResultsStudent.Name = "colResultsStudent";
            colResultsStudent.ReadOnly = true;
            // 
            // colResultsCourse
            // 
            colResultsCourse.DataPropertyName = "Course";
            colResultsCourse.HeaderText = "Course";
            colResultsCourse.Name = "colResultsCourse";
            colResultsCourse.ReadOnly = true;
            // 
            // colResultsExam
            // 
            colResultsExam.DataPropertyName = "Exam";
            colResultsExam.HeaderText = "Exam";
            colResultsExam.Name = "colResultsExam";
            colResultsExam.ReadOnly = true;
            // 
            // colResultsSubmitted
            // 
            colResultsSubmitted.DataPropertyName = "Submitted";
            colResultsSubmitted.HeaderText = "Submitted";
            colResultsSubmitted.Name = "colResultsSubmitted";
            colResultsSubmitted.ReadOnly = true;
            colResultsSubmitted.DefaultCellStyle.Format = "yyyy-MM-dd HH:mm";
            // 
            // colResultsScore
            // 
            colResultsScore.DataPropertyName = "Score";
            colResultsScore.HeaderText = "Score";
            colResultsScore.Name = "colResultsScore";
            colResultsScore.ReadOnly = true;
            colResultsScore.DefaultCellStyle.Format = "0.##";
            // 
            // colResultsMaxScore
            // 
            colResultsMaxScore.DataPropertyName = "MaxScore";
            colResultsMaxScore.HeaderText = "Max";
            colResultsMaxScore.Name = "colResultsMaxScore";
            colResultsMaxScore.ReadOnly = true;
            colResultsMaxScore.DefaultCellStyle.Format = "0.##";
            // 
            // colResultsStatus
            // 
            colResultsStatus.DataPropertyName = "Status";
            colResultsStatus.HeaderText = "Status";
            colResultsStatus.Name = "colResultsStatus";
            colResultsStatus.ReadOnly = true;
            // 
            // pnlToolbar
            // 
            pnlToolbar.Dock = DockStyle.Top;
            pnlToolbar.Height = 54;
            pnlToolbar.BackColor = Color.FromArgb(249, 250, 251);
            pnlToolbar.Name = "pnlToolbar";
            pnlToolbar.TabIndex = 1;
            // 
            // btnReview
            // 
            btnReview.Text = "Review answers";
            btnReview.Location = new Point(12, 10);
            btnReview.Size = new Size(124, 34);
            btnReview.FlatStyle = FlatStyle.Flat;
            btnReview.BackColor = Color.FromArgb(37, 99, 235);
            btnReview.ForeColor = Color.FromArgb(255, 255, 255);
            btnReview.Cursor = Cursors.Hand;
            btnReview.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnReview.UseVisualStyleBackColor = false;
            btnReview.FlatAppearance.BorderSize = 0;
            btnReview.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            btnReview.FlatAppearance.MouseDownBackColor = Color.FromArgb(30, 64, 175);
            btnReview.Name = "btnReview";
            btnReview.TabIndex = 0;
            btnReview.Click += btnReview_Click;
            // 
            // btnExport
            // 
            btnExport.Text = "Export CSV";
            btnExport.Location = new Point(144, 10);
            btnExport.Size = new Size(110, 34);
            btnExport.FlatStyle = FlatStyle.Flat;
            btnExport.BackColor = Color.FromArgb(255, 255, 255);
            btnExport.ForeColor = Color.FromArgb(31, 41, 55);
            btnExport.Cursor = Cursors.Hand;
            btnExport.Font = new Font("Segoe UI", 9F);
            btnExport.UseVisualStyleBackColor = false;
            btnExport.FlatAppearance.BorderSize = 1;
            btnExport.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnExport.FlatAppearance.MouseOverBackColor = Color.FromArgb(243, 244, 246);
            btnExport.FlatAppearance.MouseDownBackColor = Color.FromArgb(229, 231, 235);
            btnExport.Name = "btnExport";
            btnExport.TabIndex = 1;
            btnExport.Click += btnExport_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Text = "Refresh";
            btnRefresh.Location = new Point(262, 10);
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
            btnRefresh.TabIndex = 2;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // sfdCsv
            // 
            sfdCsv.Filter = "CSV files (*.csv)|*.csv";
            sfdCsv.DefaultExt = "csv";
            sfdCsv.Title = "Export results";
            // 
            // ViewResultsControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Size = new Size(1000, 600);
            Name = "ViewResultsControl";
            Controls.Add(dgvResults);
            Controls.Add(pnlToolbar);
            pnlToolbar.Controls.Add(btnReview);
            pnlToolbar.Controls.Add(btnExport);
            pnlToolbar.Controls.Add(btnRefresh);
            ((System.ComponentModel.ISupportInitialize)dgvResults).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvResults;
        private DataGridViewTextBoxColumn colResultsSessionId;
        private DataGridViewTextBoxColumn colResultsStudent;
        private DataGridViewTextBoxColumn colResultsCourse;
        private DataGridViewTextBoxColumn colResultsExam;
        private DataGridViewTextBoxColumn colResultsSubmitted;
        private DataGridViewTextBoxColumn colResultsScore;
        private DataGridViewTextBoxColumn colResultsMaxScore;
        private DataGridViewTextBoxColumn colResultsStatus;
        private Panel pnlToolbar;
        private Button btnReview;
        private Button btnExport;
        private Button btnRefresh;
        private SaveFileDialog sfdCsv;
    }
}
