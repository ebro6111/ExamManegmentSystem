#nullable disable

namespace ExamPlatform.Controls
{
    partial class GradeAnswersControl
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
            DataGridViewCellStyle dgvPendingHeaderStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle dgvPendingCellStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle dgvPendingAltStyle = new DataGridViewCellStyle();
            dgvPending = new DataGridView();
            colPendingAnswerId = new DataGridViewTextBoxColumn();
            colPendingStudent = new DataGridViewTextBoxColumn();
            colPendingCourse = new DataGridViewTextBoxColumn();
            colPendingExam = new DataGridViewTextBoxColumn();
            colPendingQuestion = new DataGridViewTextBoxColumn();
            pnlGrade = new Panel();
            pnlToolbar = new Panel();
            btnRefresh = new Button();
            lblPending = new Label();
            lblQuestionCaption = new Label();
            txtQuestionView = new TextBox();
            lblAnswerCaption = new Label();
            txtAnswerView = new TextBox();
            lblPointsCaption = new Label();
            numPoints = new NumericUpDown();
            lblMaxPoints = new Label();
            btnSaveGrade = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvPending).BeginInit();
            SuspendLayout();
            // 
            // dgvPending
            // 
            dgvPending.Columns.AddRange(new DataGridViewColumn[] { colPendingAnswerId, colPendingStudent, colPendingCourse, colPendingExam, colPendingQuestion });
            dgvPending.AllowUserToAddRows = false;
            dgvPending.AllowUserToDeleteRows = false;
            dgvPending.ReadOnly = true;
            dgvPending.MultiSelect = false;
            dgvPending.RowHeadersVisible = false;
            dgvPending.AutoGenerateColumns = false;
            dgvPending.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPending.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPending.BackgroundColor = Color.White;
            dgvPending.BorderStyle = BorderStyle.None;
            dgvPending.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvPending.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvPending.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvPending.ColumnHeadersHeight = 38;
            dgvPending.EnableHeadersVisualStyles = false;
            dgvPending.GridColor = Color.FromArgb(229, 231, 235);
            dgvPending.RowTemplate.Height = 32;
            dgvPending.Dock = DockStyle.Fill;
            dgvPending.Name = "dgvPending";
            dgvPending.TabIndex = 0;
            dgvPending.SelectionChanged += dgvPending_SelectionChanged;
            dgvPendingHeaderStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgvPendingHeaderStyle.BackColor = Color.FromArgb(30, 41, 59);
            dgvPendingHeaderStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvPendingHeaderStyle.ForeColor = Color.White;
            dgvPendingHeaderStyle.Padding = new Padding(8, 0, 0, 0);
            dgvPendingHeaderStyle.SelectionBackColor = Color.FromArgb(30, 41, 59);
            dgvPendingHeaderStyle.SelectionForeColor = Color.White;
            dgvPendingHeaderStyle.WrapMode = DataGridViewTriState.False;
            dgvPending.ColumnHeadersDefaultCellStyle = dgvPendingHeaderStyle;
            dgvPendingCellStyle.BackColor = Color.White;
            dgvPendingCellStyle.Font = new Font("Segoe UI", 9.5F);
            dgvPendingCellStyle.ForeColor = Color.FromArgb(31, 41, 55);
            dgvPendingCellStyle.Padding = new Padding(8, 0, 0, 0);
            dgvPendingCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgvPendingCellStyle.SelectionForeColor = Color.FromArgb(17, 24, 39);
            dgvPendingAltStyle.BackColor = Color.FromArgb(249, 250, 251);
            dgvPendingAltStyle.Font = new Font("Segoe UI", 9.5F);
            dgvPendingAltStyle.ForeColor = Color.FromArgb(31, 41, 55);
            dgvPendingAltStyle.Padding = new Padding(8, 0, 0, 0);
            dgvPendingAltStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgvPendingAltStyle.SelectionForeColor = Color.FromArgb(17, 24, 39);
            dgvPending.DefaultCellStyle = dgvPendingCellStyle;
            dgvPending.AlternatingRowsDefaultCellStyle = dgvPendingAltStyle;
            // 
            // colPendingAnswerId
            // 
            colPendingAnswerId.DataPropertyName = "AnswerId";
            colPendingAnswerId.HeaderText = "Id";
            colPendingAnswerId.Name = "colPendingAnswerId";
            colPendingAnswerId.ReadOnly = true;
            colPendingAnswerId.Visible = false;
            // 
            // colPendingStudent
            // 
            colPendingStudent.DataPropertyName = "Student";
            colPendingStudent.HeaderText = "Student";
            colPendingStudent.Name = "colPendingStudent";
            colPendingStudent.ReadOnly = true;
            // 
            // colPendingCourse
            // 
            colPendingCourse.DataPropertyName = "Course";
            colPendingCourse.HeaderText = "Course";
            colPendingCourse.Name = "colPendingCourse";
            colPendingCourse.ReadOnly = true;
            // 
            // colPendingExam
            // 
            colPendingExam.DataPropertyName = "Exam";
            colPendingExam.HeaderText = "Exam";
            colPendingExam.Name = "colPendingExam";
            colPendingExam.ReadOnly = true;
            // 
            // colPendingQuestion
            // 
            colPendingQuestion.DataPropertyName = "Question";
            colPendingQuestion.HeaderText = "Question";
            colPendingQuestion.Name = "colPendingQuestion";
            colPendingQuestion.ReadOnly = true;
            // 
            // pnlGrade
            // 
            pnlGrade.Dock = DockStyle.Bottom;
            pnlGrade.Height = 330;
            pnlGrade.Size = new Size(1000, 330);
            pnlGrade.BackColor = Color.FromArgb(249, 250, 251);
            pnlGrade.Name = "pnlGrade";
            pnlGrade.TabIndex = 1;
            // 
            // pnlToolbar
            // 
            pnlToolbar.Dock = DockStyle.Top;
            pnlToolbar.Height = 54;
            pnlToolbar.BackColor = Color.FromArgb(249, 250, 251);
            pnlToolbar.Name = "pnlToolbar";
            pnlToolbar.TabIndex = 2;
            // 
            // btnRefresh
            // 
            btnRefresh.Text = "Refresh";
            btnRefresh.Location = new Point(12, 10);
            btnRefresh.Size = new Size(90, 34);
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
            btnRefresh.TabIndex = 0;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // lblPending
            // 
            lblPending.AutoSize = true;
            lblPending.Location = new Point(116, 19);
            lblPending.ForeColor = Color.FromArgb(107, 114, 128);
            lblPending.Text = "";
            lblPending.Name = "lblPending";
            lblPending.TabIndex = 1;
            // 
            // lblQuestionCaption
            // 
            lblQuestionCaption.Text = "Question";
            lblQuestionCaption.Location = new Point(12, 10);
            lblQuestionCaption.AutoSize = true;
            lblQuestionCaption.ForeColor = Color.FromArgb(75, 85, 99);
            lblQuestionCaption.Name = "lblQuestionCaption";
            lblQuestionCaption.TabIndex = 0;
            // 
            // txtQuestionView
            // 
            txtQuestionView.Location = new Point(12, 30);
            txtQuestionView.Size = new Size(976, 70);
            txtQuestionView.Multiline = true;
            txtQuestionView.ReadOnly = true;
            txtQuestionView.ScrollBars = ScrollBars.Vertical;
            txtQuestionView.BackColor = Color.White;
            txtQuestionView.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtQuestionView.Name = "txtQuestionView";
            txtQuestionView.TabIndex = 1;
            // 
            // lblAnswerCaption
            // 
            lblAnswerCaption.Text = "Student's answer";
            lblAnswerCaption.Location = new Point(12, 108);
            lblAnswerCaption.AutoSize = true;
            lblAnswerCaption.ForeColor = Color.FromArgb(75, 85, 99);
            lblAnswerCaption.Name = "lblAnswerCaption";
            lblAnswerCaption.TabIndex = 2;
            // 
            // txtAnswerView
            // 
            txtAnswerView.Location = new Point(12, 128);
            txtAnswerView.Size = new Size(976, 108);
            txtAnswerView.Multiline = true;
            txtAnswerView.ReadOnly = true;
            txtAnswerView.ScrollBars = ScrollBars.Vertical;
            txtAnswerView.BackColor = Color.White;
            txtAnswerView.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtAnswerView.Name = "txtAnswerView";
            txtAnswerView.TabIndex = 3;
            // 
            // lblPointsCaption
            // 
            lblPointsCaption.Text = "Points";
            lblPointsCaption.Location = new Point(12, 250);
            lblPointsCaption.AutoSize = true;
            lblPointsCaption.ForeColor = Color.FromArgb(75, 85, 99);
            lblPointsCaption.Name = "lblPointsCaption";
            lblPointsCaption.TabIndex = 4;
            // 
            // numPoints
            // 
            numPoints.Location = new Point(12, 270);
            numPoints.Size = new Size(100, 23);
            numPoints.DecimalPlaces = 2;
            numPoints.Increment = 0.25M;
            numPoints.Maximum = 100M;
            numPoints.Name = "numPoints";
            numPoints.TabIndex = 5;
            // 
            // lblMaxPoints
            // 
            lblMaxPoints.AutoSize = true;
            lblMaxPoints.Location = new Point(122, 274);
            lblMaxPoints.ForeColor = Color.FromArgb(107, 114, 128);
            lblMaxPoints.Text = "/ 0";
            lblMaxPoints.Name = "lblMaxPoints";
            lblMaxPoints.TabIndex = 6;
            // 
            // btnSaveGrade
            // 
            btnSaveGrade.Text = "Save grade";
            btnSaveGrade.Location = new Point(230, 264);
            btnSaveGrade.Size = new Size(120, 36);
            btnSaveGrade.FlatStyle = FlatStyle.Flat;
            btnSaveGrade.BackColor = Color.FromArgb(22, 163, 74);
            btnSaveGrade.ForeColor = Color.FromArgb(255, 255, 255);
            btnSaveGrade.Cursor = Cursors.Hand;
            btnSaveGrade.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSaveGrade.UseVisualStyleBackColor = false;
            btnSaveGrade.FlatAppearance.BorderSize = 0;
            btnSaveGrade.FlatAppearance.MouseOverBackColor = Color.FromArgb(21, 128, 61);
            btnSaveGrade.FlatAppearance.MouseDownBackColor = Color.FromArgb(22, 101, 52);
            btnSaveGrade.Name = "btnSaveGrade";
            btnSaveGrade.TabIndex = 7;
            btnSaveGrade.Click += btnSaveGrade_Click;
            // 
            // GradeAnswersControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Size = new Size(1000, 600);
            Name = "GradeAnswersControl";
            Controls.Add(dgvPending);
            Controls.Add(pnlGrade);
            Controls.Add(pnlToolbar);
            pnlToolbar.Controls.Add(btnRefresh);
            pnlToolbar.Controls.Add(lblPending);
            pnlGrade.Controls.Add(lblQuestionCaption);
            pnlGrade.Controls.Add(txtQuestionView);
            pnlGrade.Controls.Add(lblAnswerCaption);
            pnlGrade.Controls.Add(txtAnswerView);
            pnlGrade.Controls.Add(lblPointsCaption);
            pnlGrade.Controls.Add(numPoints);
            pnlGrade.Controls.Add(lblMaxPoints);
            pnlGrade.Controls.Add(btnSaveGrade);
            ((System.ComponentModel.ISupportInitialize)dgvPending).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvPending;
        private DataGridViewTextBoxColumn colPendingAnswerId;
        private DataGridViewTextBoxColumn colPendingStudent;
        private DataGridViewTextBoxColumn colPendingCourse;
        private DataGridViewTextBoxColumn colPendingExam;
        private DataGridViewTextBoxColumn colPendingQuestion;
        private Panel pnlGrade;
        private Panel pnlToolbar;
        private Button btnRefresh;
        private Label lblPending;
        private Label lblQuestionCaption;
        private TextBox txtQuestionView;
        private Label lblAnswerCaption;
        private TextBox txtAnswerView;
        private Label lblPointsCaption;
        private NumericUpDown numPoints;
        private Label lblMaxPoints;
        private Button btnSaveGrade;
    }
}
