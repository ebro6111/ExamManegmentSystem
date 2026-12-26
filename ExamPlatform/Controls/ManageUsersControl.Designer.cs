#nullable disable

namespace ExamPlatform.Controls
{
    partial class ManageUsersControl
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
            DataGridViewCellStyle dgvUsersHeaderStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle dgvUsersCellStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle dgvUsersAltStyle = new DataGridViewCellStyle();
            dgvUsers = new DataGridView();
            colUsersId = new DataGridViewTextBoxColumn();
            colUsersUsername = new DataGridViewTextBoxColumn();
            colUsersFullName = new DataGridViewTextBoxColumn();
            colUsersEmail = new DataGridViewTextBoxColumn();
            colUsersRole = new DataGridViewTextBoxColumn();
            colUsersActive = new DataGridViewTextBoxColumn();
            colUsersCreated = new DataGridViewTextBoxColumn();
            pnlToolbar = new Panel();
            btnAdd = new Button();
            btnEdit = new Button();
            btnToggleActive = new Button();
            btnResetPassword = new Button();
            btnDelete = new Button();
            btnRefresh = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            SuspendLayout();
            // 
            // dgvUsers
            // 
            dgvUsers.Columns.AddRange(new DataGridViewColumn[] { colUsersId, colUsersUsername, colUsersFullName, colUsersEmail, colUsersRole, colUsersActive, colUsersCreated });
            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.AllowUserToDeleteRows = false;
            dgvUsers.ReadOnly = true;
            dgvUsers.MultiSelect = false;
            dgvUsers.RowHeadersVisible = false;
            dgvUsers.AutoGenerateColumns = false;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsers.BackgroundColor = Color.White;
            dgvUsers.BorderStyle = BorderStyle.None;
            dgvUsers.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvUsers.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvUsers.ColumnHeadersHeight = 38;
            dgvUsers.EnableHeadersVisualStyles = false;
            dgvUsers.GridColor = Color.FromArgb(229, 231, 235);
            dgvUsers.RowTemplate.Height = 32;
            dgvUsers.Dock = DockStyle.Fill;
            dgvUsers.Name = "dgvUsers";
            dgvUsers.TabIndex = 0;
            dgvUsersHeaderStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgvUsersHeaderStyle.BackColor = Color.FromArgb(30, 41, 59);
            dgvUsersHeaderStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvUsersHeaderStyle.ForeColor = Color.White;
            dgvUsersHeaderStyle.Padding = new Padding(8, 0, 0, 0);
            dgvUsersHeaderStyle.SelectionBackColor = Color.FromArgb(30, 41, 59);
            dgvUsersHeaderStyle.SelectionForeColor = Color.White;
            dgvUsersHeaderStyle.WrapMode = DataGridViewTriState.False;
            dgvUsers.ColumnHeadersDefaultCellStyle = dgvUsersHeaderStyle;
            dgvUsersCellStyle.BackColor = Color.White;
            dgvUsersCellStyle.Font = new Font("Segoe UI", 9.5F);
            dgvUsersCellStyle.ForeColor = Color.FromArgb(31, 41, 55);
            dgvUsersCellStyle.Padding = new Padding(8, 0, 0, 0);
            dgvUsersCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgvUsersCellStyle.SelectionForeColor = Color.FromArgb(17, 24, 39);
            dgvUsersAltStyle.BackColor = Color.FromArgb(249, 250, 251);
            dgvUsersAltStyle.Font = new Font("Segoe UI", 9.5F);
            dgvUsersAltStyle.ForeColor = Color.FromArgb(31, 41, 55);
            dgvUsersAltStyle.Padding = new Padding(8, 0, 0, 0);
            dgvUsersAltStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgvUsersAltStyle.SelectionForeColor = Color.FromArgb(17, 24, 39);
            dgvUsers.DefaultCellStyle = dgvUsersCellStyle;
            dgvUsers.AlternatingRowsDefaultCellStyle = dgvUsersAltStyle;
            // 
            // colUsersId
            // 
            colUsersId.DataPropertyName = "Id";
            colUsersId.HeaderText = "Id";
            colUsersId.Name = "colUsersId";
            colUsersId.ReadOnly = true;
            colUsersId.Visible = false;
            // 
            // colUsersUsername
            // 
            colUsersUsername.DataPropertyName = "Username";
            colUsersUsername.HeaderText = "Username";
            colUsersUsername.Name = "colUsersUsername";
            colUsersUsername.ReadOnly = true;
            // 
            // colUsersFullName
            // 
            colUsersFullName.DataPropertyName = "FullName";
            colUsersFullName.HeaderText = "Full name";
            colUsersFullName.Name = "colUsersFullName";
            colUsersFullName.ReadOnly = true;
            // 
            // colUsersEmail
            // 
            colUsersEmail.DataPropertyName = "Email";
            colUsersEmail.HeaderText = "Email";
            colUsersEmail.Name = "colUsersEmail";
            colUsersEmail.ReadOnly = true;
            // 
            // colUsersRole
            // 
            colUsersRole.DataPropertyName = "Role";
            colUsersRole.HeaderText = "Role";
            colUsersRole.Name = "colUsersRole";
            colUsersRole.ReadOnly = true;
            // 
            // colUsersActive
            // 
            colUsersActive.DataPropertyName = "Active";
            colUsersActive.HeaderText = "Active";
            colUsersActive.Name = "colUsersActive";
            colUsersActive.ReadOnly = true;
            // 
            // colUsersCreated
            // 
            colUsersCreated.DataPropertyName = "Created";
            colUsersCreated.HeaderText = "Created";
            colUsersCreated.Name = "colUsersCreated";
            colUsersCreated.ReadOnly = true;
            colUsersCreated.DefaultCellStyle.Format = "yyyy-MM-dd HH:mm";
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
            btnAdd.Text = "Add user";
            btnAdd.Location = new Point(12, 10);
            btnAdd.Size = new Size(90, 34);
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
            btnEdit.Location = new Point(110, 10);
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
            // btnToggleActive
            // 
            btnToggleActive.Text = "Activate / Deactivate";
            btnToggleActive.Location = new Point(198, 10);
            btnToggleActive.Size = new Size(150, 34);
            btnToggleActive.FlatStyle = FlatStyle.Flat;
            btnToggleActive.BackColor = Color.FromArgb(255, 255, 255);
            btnToggleActive.ForeColor = Color.FromArgb(31, 41, 55);
            btnToggleActive.Cursor = Cursors.Hand;
            btnToggleActive.Font = new Font("Segoe UI", 9F);
            btnToggleActive.UseVisualStyleBackColor = false;
            btnToggleActive.FlatAppearance.BorderSize = 1;
            btnToggleActive.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnToggleActive.FlatAppearance.MouseOverBackColor = Color.FromArgb(243, 244, 246);
            btnToggleActive.FlatAppearance.MouseDownBackColor = Color.FromArgb(229, 231, 235);
            btnToggleActive.Name = "btnToggleActive";
            btnToggleActive.TabIndex = 2;
            btnToggleActive.Click += btnToggleActive_Click;
            // 
            // btnResetPassword
            // 
            btnResetPassword.Text = "Reset password";
            btnResetPassword.Location = new Point(356, 10);
            btnResetPassword.Size = new Size(124, 34);
            btnResetPassword.FlatStyle = FlatStyle.Flat;
            btnResetPassword.BackColor = Color.FromArgb(255, 255, 255);
            btnResetPassword.ForeColor = Color.FromArgb(31, 41, 55);
            btnResetPassword.Cursor = Cursors.Hand;
            btnResetPassword.Font = new Font("Segoe UI", 9F);
            btnResetPassword.UseVisualStyleBackColor = false;
            btnResetPassword.FlatAppearance.BorderSize = 1;
            btnResetPassword.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnResetPassword.FlatAppearance.MouseOverBackColor = Color.FromArgb(243, 244, 246);
            btnResetPassword.FlatAppearance.MouseDownBackColor = Color.FromArgb(229, 231, 235);
            btnResetPassword.Name = "btnResetPassword";
            btnResetPassword.TabIndex = 3;
            btnResetPassword.Click += btnResetPassword_Click;
            // 
            // btnDelete
            // 
            btnDelete.Text = "Delete";
            btnDelete.Location = new Point(488, 10);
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
            btnRefresh.Location = new Point(576, 10);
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
            // ManageUsersControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Size = new Size(1000, 600);
            Name = "ManageUsersControl";
            Controls.Add(dgvUsers);
            Controls.Add(pnlToolbar);
            pnlToolbar.Controls.Add(btnAdd);
            pnlToolbar.Controls.Add(btnEdit);
            pnlToolbar.Controls.Add(btnToggleActive);
            pnlToolbar.Controls.Add(btnResetPassword);
            pnlToolbar.Controls.Add(btnDelete);
            pnlToolbar.Controls.Add(btnRefresh);
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvUsers;
        private DataGridViewTextBoxColumn colUsersId;
        private DataGridViewTextBoxColumn colUsersUsername;
        private DataGridViewTextBoxColumn colUsersFullName;
        private DataGridViewTextBoxColumn colUsersEmail;
        private DataGridViewTextBoxColumn colUsersRole;
        private DataGridViewTextBoxColumn colUsersActive;
        private DataGridViewTextBoxColumn colUsersCreated;
        private Panel pnlToolbar;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnToggleActive;
        private Button btnResetPassword;
        private Button btnDelete;
        private Button btnRefresh;
    }
}
