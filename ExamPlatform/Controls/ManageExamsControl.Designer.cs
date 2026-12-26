#nullable disable

namespace ExamPlatform.Controls
{
    partial class ManageExamsControl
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
            colExamsId = new DataGridViewTextBoxColumn();
            colExamsTitle = new DataGridViewTextBoxColumn();
            colExamsCourse = new DataGridViewTextBoxColumn();
            colExamsDuration = new DataGridViewTextBoxColumn();
            colExamsQuestions = new DataGridViewTextBoxColumn();
            colExamsAttempts = new DataGridViewTextBoxColumn();
            colExamsPublished = new DataGridViewTextBoxColumn();
            pnlToolbar = new Panel();
            btnAdd = new Button();
            btnEdit = new Button();
            btnQuestions = new Button();
            btnPublish = new Button();
            btnDelete = new Button();
            btnRefresh = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvExams).BeginInit();
            SuspendLayout();
            // 
            // dgvExams
            // 
            dgvExams.Columns.AddRange(new DataGridViewColumn[] { colExamsId, colExamsTitle, colExamsCourse, colExamsDuration, colExamsQuestions, colExamsAttempts, colExamsPublished });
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
            // colExamsId
            // 
            colExamsId.DataPropertyName = "Id";
            colExamsId.HeaderText = "Id";
            colExamsId.Name = "colExamsId";
            colExamsId.ReadOnly = true;
            colExamsId.Visible = false;
            // 
            // colExamsTitle
            // 
            colExamsTitle.DataPropertyName = "Title";
            colExamsTitle.HeaderText = "Title";
            colExamsTitle.Name = "colExamsTitle";
            colExamsTitle.ReadOnly = true;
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
            // colExamsAttempts
            // 
            colExamsAttempts.DataPropertyName = "Attempts";
            colExamsAttempts.HeaderText = "Attempts";
            colExamsAttempts.Name = "colExamsAttempts";
            colExamsAttempts.ReadOnly = true;
            // 
            // colExamsPublished
            // 
            colExamsPublished.DataPropertyName = "Published";
            colExamsPublished.HeaderText = "Published";
            colExamsPublished.Name = "colExamsPublished";
            colExamsPublished.ReadOnly = true;
            // 
            // pnlToolbar
            // 
            pnlToolbar.Dock = DockStyle.Top;
            pnlToolbar.Height = 54;
            pnlToolbar.BackColor = Color.FromArgb(249, 250, 251);
            pnlToolbar.Name = "pnlToolbar";
            pnlToolbar.TabIndex = 1;
            // 
            // btnAdd
            // 
            btnAdd.Text = "Add exam";
            btnAdd.Location = new Point(12, 10);
            btnAdd.Size = new Size(92, 34);
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.BackColor = Color.FromArgb(37, 99, 235);
            btnAdd.ForeColor = Color.FromArgb(255, 255, 255);
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            btnAdd.FlatAppearance.MouseDownBackColor = Color.FromArgb(30, 64, 175);
            btnAdd.Name = "btnAdd";
            btnAdd.TabIndex = 0;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnEdit
            // 
            btnEdit.Text = "Edit";
            btnEdit.Location = new Point(112, 10);
            btnEdit.Size = new Size(80, 34);
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.BackColor = Color.FromArgb(255, 255, 255);
            btnEdit.ForeColor = Color.FromArgb(31, 41, 55);
            btnEdit.Cursor = Cursors.Hand;
            btnEdit.Font = new Font("Segoe UI", 9F);
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.FlatAppearance.BorderSize = 1;
            btnEdit.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnEdit.FlatAppearance.MouseOverBackColor = Color.FromArgb(243, 244, 246);
            btnEdit.FlatAppearance.MouseDownBackColor = Color.FromArgb(229, 231, 235);
            btnEdit.Name = "btnEdit";
            btnEdit.TabIndex = 1;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnQuestions
            // 
            btnQuestions.Text = "Questions";
            btnQuestions.Location = new Point(200, 10);
            btnQuestions.Size = new Size(100, 34);
            btnQuestions.FlatStyle = FlatStyle.Flat;
            btnQuestions.BackColor = Color.FromArgb(255, 255, 255);
            btnQuestions.ForeColor = Color.FromArgb(31, 41, 55);
            btnQuestions.Cursor = Cursors.Hand;
            btnQuestions.Font = new Font("Segoe UI", 9F);
            btnQuestions.UseVisualStyleBackColor = false;
            btnQuestions.FlatAppearance.BorderSize = 1;
            btnQuestions.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnQuestions.FlatAppearance.MouseOverBackColor = Color.FromArgb(243, 244, 246);
            btnQuestions.FlatAppearance.MouseDownBackColor = Color.FromArgb(229, 231, 235);
            btnQuestions.Name = "btnQuestions";
            btnQuestions.TabIndex = 2;
            btnQuestions.Click += btnQuestions_Click;
            // 
            // btnPublish
            // 
            btnPublish.Text = "Publish / Unpublish";
            btnPublish.Location = new Point(308, 10);
            btnPublish.Size = new Size(142, 34);
            btnPublish.FlatStyle = FlatStyle.Flat;
            btnPublish.BackColor = Color.FromArgb(22, 163, 74);
            btnPublish.ForeColor = Color.FromArgb(255, 255, 255);
            btnPublish.Cursor = Cursors.Hand;
            btnPublish.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnPublish.UseVisualStyleBackColor = false;
            btnPublish.FlatAppearance.BorderSize = 0;
            btnPublish.FlatAppearance.MouseOverBackColor = Color.FromArgb(21, 128, 61);
            btnPublish.FlatAppearance.MouseDownBackColor = Color.FromArgb(22, 101, 52);
            btnPublish.Name = "btnPublish";
            btnPublish.TabIndex = 3;
            btnPublish.Click += btnPublish_Click;
            // 
            // btnDelete
            // 
            btnDelete.Text = "Delete";
            btnDelete.Location = new Point(458, 10);
            btnDelete.Size = new Size(80, 34);
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.BackColor = Color.FromArgb(220, 38, 38);
            btnDelete.ForeColor = Color.FromArgb(255, 255, 255);
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatAppearance.MouseOverBackColor = Color.FromArgb(185, 28, 28);
            btnDelete.FlatAppearance.MouseDownBackColor = Color.FromArgb(153, 27, 27);
            btnDelete.Name = "btnDelete";
            btnDelete.TabIndex = 4;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Text = "Refresh";
            btnRefresh.Location = new Point(546, 10);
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
            btnRefresh.TabIndex = 5;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // ManageExamsControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Size = new Size(1000, 600);
            Name = "ManageExamsControl";
            Controls.Add(dgvExams);
            Controls.Add(pnlToolbar);
            pnlToolbar.Controls.Add(btnAdd);
            pnlToolbar.Controls.Add(btnEdit);
            pnlToolbar.Controls.Add(btnQuestions);
            pnlToolbar.Controls.Add(btnPublish);
            pnlToolbar.Controls.Add(btnDelete);
            pnlToolbar.Controls.Add(btnRefresh);
            ((System.ComponentModel.ISupportInitialize)dgvExams).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvExams;
        private DataGridViewTextBoxColumn colExamsId;
        private DataGridViewTextBoxColumn colExamsTitle;
        private DataGridViewTextBoxColumn colExamsCourse;
        private DataGridViewTextBoxColumn colExamsDuration;
        private DataGridViewTextBoxColumn colExamsQuestions;
        private DataGridViewTextBoxColumn colExamsAttempts;
        private DataGridViewTextBoxColumn colExamsPublished;
        private Panel pnlToolbar;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnQuestions;
        private Button btnPublish;
        private Button btnDelete;
        private Button btnRefresh;
    }
}
