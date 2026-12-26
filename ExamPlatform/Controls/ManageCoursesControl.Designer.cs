#nullable disable

namespace ExamPlatform.Controls
{
    partial class ManageCoursesControl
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
            DataGridViewCellStyle dgvCoursesHeaderStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle dgvCoursesCellStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle dgvCoursesAltStyle = new DataGridViewCellStyle();
            dgvCourses = new DataGridView();
            colCoursesId = new DataGridViewTextBoxColumn();
            colCoursesCode = new DataGridViewTextBoxColumn();
            colCoursesName = new DataGridViewTextBoxColumn();
            colCoursesTeacher = new DataGridViewTextBoxColumn();
            colCoursesStudents = new DataGridViewTextBoxColumn();
            colCoursesActive = new DataGridViewTextBoxColumn();
            pnlToolbar = new Panel();
            btnAdd = new Button();
            btnEdit = new Button();
            btnEnroll = new Button();
            btnDelete = new Button();
            btnRefresh = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvCourses).BeginInit();
            SuspendLayout();
            // 
            // dgvCourses
            // 
            dgvCourses.Columns.AddRange(new DataGridViewColumn[] { colCoursesId, colCoursesCode, colCoursesName, colCoursesTeacher, colCoursesStudents, colCoursesActive });
            dgvCourses.AllowUserToAddRows = false;
            dgvCourses.AllowUserToDeleteRows = false;
            dgvCourses.ReadOnly = true;
            dgvCourses.MultiSelect = false;
            dgvCourses.RowHeadersVisible = false;
            dgvCourses.AutoGenerateColumns = false;
            dgvCourses.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCourses.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCourses.BackgroundColor = Color.White;
            dgvCourses.BorderStyle = BorderStyle.None;
            dgvCourses.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvCourses.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvCourses.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvCourses.ColumnHeadersHeight = 38;
            dgvCourses.EnableHeadersVisualStyles = false;
            dgvCourses.GridColor = Color.FromArgb(229, 231, 235);
            dgvCourses.RowTemplate.Height = 32;
            dgvCourses.Dock = DockStyle.Fill;
            dgvCourses.Name = "dgvCourses";
            dgvCourses.TabIndex = 0;
            dgvCoursesHeaderStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgvCoursesHeaderStyle.BackColor = Color.FromArgb(30, 41, 59);
            dgvCoursesHeaderStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvCoursesHeaderStyle.ForeColor = Color.White;
            dgvCoursesHeaderStyle.Padding = new Padding(8, 0, 0, 0);
            dgvCoursesHeaderStyle.SelectionBackColor = Color.FromArgb(30, 41, 59);
            dgvCoursesHeaderStyle.SelectionForeColor = Color.White;
            dgvCoursesHeaderStyle.WrapMode = DataGridViewTriState.False;
            dgvCourses.ColumnHeadersDefaultCellStyle = dgvCoursesHeaderStyle;
            dgvCoursesCellStyle.BackColor = Color.White;
            dgvCoursesCellStyle.Font = new Font("Segoe UI", 9.5F);
            dgvCoursesCellStyle.ForeColor = Color.FromArgb(31, 41, 55);
            dgvCoursesCellStyle.Padding = new Padding(8, 0, 0, 0);
            dgvCoursesCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgvCoursesCellStyle.SelectionForeColor = Color.FromArgb(17, 24, 39);
            dgvCoursesAltStyle.BackColor = Color.FromArgb(249, 250, 251);
            dgvCoursesAltStyle.Font = new Font("Segoe UI", 9.5F);
            dgvCoursesAltStyle.ForeColor = Color.FromArgb(31, 41, 55);
            dgvCoursesAltStyle.Padding = new Padding(8, 0, 0, 0);
            dgvCoursesAltStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgvCoursesAltStyle.SelectionForeColor = Color.FromArgb(17, 24, 39);
            dgvCourses.DefaultCellStyle = dgvCoursesCellStyle;
            dgvCourses.AlternatingRowsDefaultCellStyle = dgvCoursesAltStyle;
            // 
            // colCoursesId
            // 
            colCoursesId.DataPropertyName = "Id";
            colCoursesId.HeaderText = "Id";
            colCoursesId.Name = "colCoursesId";
            colCoursesId.ReadOnly = true;
            colCoursesId.Visible = false;
            // 
            // colCoursesCode
            // 
            colCoursesCode.DataPropertyName = "Code";
            colCoursesCode.HeaderText = "Code";
            colCoursesCode.Name = "colCoursesCode";
            colCoursesCode.ReadOnly = true;
            // 
            // colCoursesName
            // 
            colCoursesName.DataPropertyName = "Name";
            colCoursesName.HeaderText = "Name";
            colCoursesName.Name = "colCoursesName";
            colCoursesName.ReadOnly = true;
            // 
            // colCoursesTeacher
            // 
            colCoursesTeacher.DataPropertyName = "Teacher";
            colCoursesTeacher.HeaderText = "Teacher";
            colCoursesTeacher.Name = "colCoursesTeacher";
            colCoursesTeacher.ReadOnly = true;
            // 
            // colCoursesStudents
            // 
            colCoursesStudents.DataPropertyName = "Students";
            colCoursesStudents.HeaderText = "Students";
            colCoursesStudents.Name = "colCoursesStudents";
            colCoursesStudents.ReadOnly = true;
            // 
            // colCoursesActive
            // 
            colCoursesActive.DataPropertyName = "Active";
            colCoursesActive.HeaderText = "Active";
            colCoursesActive.Name = "colCoursesActive";
            colCoursesActive.ReadOnly = true;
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
            btnAdd.Text = "Add course";
            btnAdd.Location = new Point(12, 10);
            btnAdd.Size = new Size(100, 34);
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
            btnEdit.Location = new Point(120, 10);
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
            // btnEnroll
            // 
            btnEnroll.Text = "Enroll students";
            btnEnroll.Location = new Point(208, 10);
            btnEnroll.Size = new Size(124, 34);
            btnEnroll.FlatStyle = FlatStyle.Flat;
            btnEnroll.BackColor = Color.FromArgb(255, 255, 255);
            btnEnroll.ForeColor = Color.FromArgb(31, 41, 55);
            btnEnroll.Cursor = Cursors.Hand;
            btnEnroll.Font = new Font("Segoe UI", 9F);
            btnEnroll.UseVisualStyleBackColor = false;
            btnEnroll.FlatAppearance.BorderSize = 1;
            btnEnroll.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnEnroll.FlatAppearance.MouseOverBackColor = Color.FromArgb(243, 244, 246);
            btnEnroll.FlatAppearance.MouseDownBackColor = Color.FromArgb(229, 231, 235);
            btnEnroll.Name = "btnEnroll";
            btnEnroll.TabIndex = 2;
            btnEnroll.Click += btnEnroll_Click;
            // 
            // btnDelete
            // 
            btnDelete.Text = "Delete";
            btnDelete.Location = new Point(340, 10);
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
            btnDelete.TabIndex = 3;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Text = "Refresh";
            btnRefresh.Location = new Point(428, 10);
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
            btnRefresh.TabIndex = 4;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // ManageCoursesControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Size = new Size(1000, 600);
            Name = "ManageCoursesControl";
            Controls.Add(dgvCourses);
            Controls.Add(pnlToolbar);
            pnlToolbar.Controls.Add(btnAdd);
            pnlToolbar.Controls.Add(btnEdit);
            pnlToolbar.Controls.Add(btnEnroll);
            pnlToolbar.Controls.Add(btnDelete);
            pnlToolbar.Controls.Add(btnRefresh);
            ((System.ComponentModel.ISupportInitialize)dgvCourses).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvCourses;
        private DataGridViewTextBoxColumn colCoursesId;
        private DataGridViewTextBoxColumn colCoursesCode;
        private DataGridViewTextBoxColumn colCoursesName;
        private DataGridViewTextBoxColumn colCoursesTeacher;
        private DataGridViewTextBoxColumn colCoursesStudents;
        private DataGridViewTextBoxColumn colCoursesActive;
        private Panel pnlToolbar;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnEnroll;
        private Button btnDelete;
        private Button btnRefresh;
    }
}
