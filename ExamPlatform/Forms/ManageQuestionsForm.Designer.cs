#nullable disable

namespace ExamPlatform.Forms
{
    partial class ManageQuestionsForm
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
            DataGridViewCellStyle dgvQuestionsHeaderStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle dgvQuestionsCellStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle dgvQuestionsAltStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle dgvOptionsHeaderStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle dgvOptionsCellStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle dgvOptionsAltStyle = new DataGridViewCellStyle();
            pnlMain = new Panel();
            pnlLeft = new Panel();
            pnlTop = new Panel();
            lblExamTitle = new Label();
            dgvQuestions = new DataGridView();
            colQuestionsId = new DataGridViewTextBoxColumn();
            colQuestionsNo = new DataGridViewTextBoxColumn();
            colQuestionsQuestion = new DataGridViewTextBoxColumn();
            colQuestionsType = new DataGridViewTextBoxColumn();
            colQuestionsPoints = new DataGridViewTextBoxColumn();
            pnlLeftButtons = new Panel();
            btnNew = new Button();
            btnDeleteQuestion = new Button();
            lblText = new Label();
            txtQuestionText = new TextBox();
            lblType = new Label();
            cboType = new ComboBox();
            lblPoints = new Label();
            numPoints = new NumericUpDown();
            lblOptions = new Label();
            dgvOptions = new DataGridView();
            colOptionsOptiontext = new DataGridViewTextBoxColumn();
            colOptionsCorrect = new DataGridViewCheckBoxColumn();
            lblLocked = new Label();
            btnSave = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvQuestions).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvOptions).BeginInit();
            SuspendLayout();
            // 
            // pnlMain
            // 
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Padding = new Padding(12);
            pnlMain.Location = new Point(380, 52);
            pnlMain.Size = new Size(660, 608);
            pnlMain.BackColor = Color.White;
            pnlMain.Name = "pnlMain";
            pnlMain.TabIndex = 0;
            // 
            // pnlLeft
            // 
            pnlLeft.Dock = DockStyle.Left;
            pnlLeft.Width = 380;
            pnlLeft.Size = new Size(380, 608);
            pnlLeft.BackColor = Color.White;
            pnlLeft.Name = "pnlLeft";
            pnlLeft.TabIndex = 1;
            // 
            // pnlTop
            // 
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Height = 52;
            pnlTop.Size = new Size(1040, 52);
            pnlTop.BackColor = Color.FromArgb(30, 41, 59);
            pnlTop.Name = "pnlTop";
            pnlTop.TabIndex = 2;
            // 
            // lblExamTitle
            // 
            lblExamTitle.AutoSize = true;
            lblExamTitle.Location = new Point(16, 13);
            lblExamTitle.ForeColor = Color.White;
            lblExamTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblExamTitle.Text = "Exam";
            lblExamTitle.Name = "lblExamTitle";
            lblExamTitle.TabIndex = 0;
            // 
            // dgvQuestions
            // 
            dgvQuestions.Columns.AddRange(new DataGridViewColumn[] { colQuestionsId, colQuestionsNo, colQuestionsQuestion, colQuestionsType, colQuestionsPoints });
            dgvQuestions.AllowUserToAddRows = false;
            dgvQuestions.AllowUserToDeleteRows = false;
            dgvQuestions.ReadOnly = true;
            dgvQuestions.MultiSelect = false;
            dgvQuestions.RowHeadersVisible = false;
            dgvQuestions.AutoGenerateColumns = false;
            dgvQuestions.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvQuestions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvQuestions.BackgroundColor = Color.White;
            dgvQuestions.BorderStyle = BorderStyle.None;
            dgvQuestions.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvQuestions.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvQuestions.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvQuestions.ColumnHeadersHeight = 38;
            dgvQuestions.EnableHeadersVisualStyles = false;
            dgvQuestions.GridColor = Color.FromArgb(229, 231, 235);
            dgvQuestions.RowTemplate.Height = 32;
            dgvQuestions.Dock = DockStyle.Fill;
            dgvQuestions.Name = "dgvQuestions";
            dgvQuestions.TabIndex = 0;
            dgvQuestions.SelectionChanged += dgvQuestions_SelectionChanged;
            dgvQuestionsHeaderStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgvQuestionsHeaderStyle.BackColor = Color.FromArgb(30, 41, 59);
            dgvQuestionsHeaderStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvQuestionsHeaderStyle.ForeColor = Color.White;
            dgvQuestionsHeaderStyle.Padding = new Padding(8, 0, 0, 0);
            dgvQuestionsHeaderStyle.SelectionBackColor = Color.FromArgb(30, 41, 59);
            dgvQuestionsHeaderStyle.SelectionForeColor = Color.White;
            dgvQuestionsHeaderStyle.WrapMode = DataGridViewTriState.False;
            dgvQuestions.ColumnHeadersDefaultCellStyle = dgvQuestionsHeaderStyle;
            dgvQuestionsCellStyle.BackColor = Color.White;
            dgvQuestionsCellStyle.Font = new Font("Segoe UI", 9.5F);
            dgvQuestionsCellStyle.ForeColor = Color.FromArgb(31, 41, 55);
            dgvQuestionsCellStyle.Padding = new Padding(8, 0, 0, 0);
            dgvQuestionsCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgvQuestionsCellStyle.SelectionForeColor = Color.FromArgb(17, 24, 39);
            dgvQuestionsAltStyle.BackColor = Color.FromArgb(249, 250, 251);
            dgvQuestionsAltStyle.Font = new Font("Segoe UI", 9.5F);
            dgvQuestionsAltStyle.ForeColor = Color.FromArgb(31, 41, 55);
            dgvQuestionsAltStyle.Padding = new Padding(8, 0, 0, 0);
            dgvQuestionsAltStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgvQuestionsAltStyle.SelectionForeColor = Color.FromArgb(17, 24, 39);
            dgvQuestions.DefaultCellStyle = dgvQuestionsCellStyle;
            dgvQuestions.AlternatingRowsDefaultCellStyle = dgvQuestionsAltStyle;
            // 
            // colQuestionsId
            // 
            colQuestionsId.DataPropertyName = "Id";
            colQuestionsId.HeaderText = "Id";
            colQuestionsId.Name = "colQuestionsId";
            colQuestionsId.ReadOnly = true;
            colQuestionsId.Visible = false;
            // 
            // colQuestionsNo
            // 
            colQuestionsNo.DataPropertyName = "No";
            colQuestionsNo.HeaderText = "No";
            colQuestionsNo.Name = "colQuestionsNo";
            colQuestionsNo.ReadOnly = true;
            colQuestionsNo.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            colQuestionsNo.Width = 40;
            // 
            // colQuestionsQuestion
            // 
            colQuestionsQuestion.DataPropertyName = "Question";
            colQuestionsQuestion.HeaderText = "Question";
            colQuestionsQuestion.Name = "colQuestionsQuestion";
            colQuestionsQuestion.ReadOnly = true;
            // 
            // colQuestionsType
            // 
            colQuestionsType.DataPropertyName = "Type";
            colQuestionsType.HeaderText = "Type";
            colQuestionsType.Name = "colQuestionsType";
            colQuestionsType.ReadOnly = true;
            colQuestionsType.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            colQuestionsType.Width = 60;
            // 
            // colQuestionsPoints
            // 
            colQuestionsPoints.DataPropertyName = "Points";
            colQuestionsPoints.HeaderText = "Points";
            colQuestionsPoints.Name = "colQuestionsPoints";
            colQuestionsPoints.ReadOnly = true;
            colQuestionsPoints.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            colQuestionsPoints.Width = 55;
            // 
            // pnlLeftButtons
            // 
            pnlLeftButtons.Dock = DockStyle.Bottom;
            pnlLeftButtons.Height = 52;
            pnlLeftButtons.BackColor = Color.FromArgb(243, 244, 246);
            pnlLeftButtons.Name = "pnlLeftButtons";
            pnlLeftButtons.TabIndex = 1;
            // 
            // btnNew
            // 
            btnNew.Text = "New question";
            btnNew.Location = new Point(10, 9);
            btnNew.Size = new Size(120, 34);
            btnNew.FlatStyle = FlatStyle.Flat;
            btnNew.BackColor = Color.FromArgb(37, 99, 235);
            btnNew.ForeColor = Color.FromArgb(255, 255, 255);
            btnNew.Cursor = Cursors.Hand;
            btnNew.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnNew.UseVisualStyleBackColor = false;
            btnNew.FlatAppearance.BorderSize = 0;
            btnNew.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            btnNew.FlatAppearance.MouseDownBackColor = Color.FromArgb(30, 64, 175);
            btnNew.Name = "btnNew";
            btnNew.TabIndex = 0;
            btnNew.Click += btnNew_Click;
            // 
            // btnDeleteQuestion
            // 
            btnDeleteQuestion.Text = "Delete";
            btnDeleteQuestion.Location = new Point(138, 9);
            btnDeleteQuestion.Size = new Size(90, 34);
            btnDeleteQuestion.FlatStyle = FlatStyle.Flat;
            btnDeleteQuestion.BackColor = Color.FromArgb(220, 38, 38);
            btnDeleteQuestion.ForeColor = Color.FromArgb(255, 255, 255);
            btnDeleteQuestion.Cursor = Cursors.Hand;
            btnDeleteQuestion.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDeleteQuestion.UseVisualStyleBackColor = false;
            btnDeleteQuestion.FlatAppearance.BorderSize = 0;
            btnDeleteQuestion.FlatAppearance.MouseOverBackColor = Color.FromArgb(185, 28, 28);
            btnDeleteQuestion.FlatAppearance.MouseDownBackColor = Color.FromArgb(153, 27, 27);
            btnDeleteQuestion.Name = "btnDeleteQuestion";
            btnDeleteQuestion.TabIndex = 1;
            btnDeleteQuestion.Click += btnDeleteQuestion_Click;
            // 
            // lblText
            // 
            lblText.Text = "Question text";
            lblText.Location = new Point(12, 8);
            lblText.AutoSize = true;
            lblText.ForeColor = Color.FromArgb(75, 85, 99);
            lblText.Name = "lblText";
            lblText.TabIndex = 0;
            // 
            // txtQuestionText
            // 
            txtQuestionText.Location = new Point(12, 28);
            txtQuestionText.Size = new Size(636, 110);
            txtQuestionText.Multiline = true;
            txtQuestionText.AcceptsReturn = true;
            txtQuestionText.ScrollBars = ScrollBars.Vertical;
            txtQuestionText.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtQuestionText.Name = "txtQuestionText";
            txtQuestionText.TabIndex = 1;
            // 
            // lblType
            // 
            lblType.Text = "Type";
            lblType.Location = new Point(12, 152);
            lblType.AutoSize = true;
            lblType.ForeColor = Color.FromArgb(75, 85, 99);
            lblType.Name = "lblType";
            lblType.TabIndex = 2;
            // 
            // cboType
            // 
            cboType.Items.AddRange(new object[] { "MCQ", "Essay" });
            cboType.Location = new Point(12, 172);
            cboType.Size = new Size(140, 23);
            cboType.DropDownStyle = ComboBoxStyle.DropDownList;
            cboType.Name = "cboType";
            cboType.TabIndex = 3;
            cboType.SelectedIndexChanged += cboType_SelectedIndexChanged;
            // 
            // lblPoints
            // 
            lblPoints.Text = "Points";
            lblPoints.Location = new Point(170, 152);
            lblPoints.AutoSize = true;
            lblPoints.ForeColor = Color.FromArgb(75, 85, 99);
            lblPoints.Name = "lblPoints";
            lblPoints.TabIndex = 4;
            // 
            // numPoints
            // 
            numPoints.Location = new Point(170, 172);
            numPoints.Size = new Size(90, 23);
            numPoints.DecimalPlaces = 2;
            numPoints.Increment = 0.25M;
            numPoints.Minimum = 0.25M;
            numPoints.Maximum = 100M;
            numPoints.Value = 1M;
            numPoints.Name = "numPoints";
            numPoints.TabIndex = 5;
            // 
            // lblOptions
            // 
            lblOptions.Text = "Options (MCQ): tick exactly one correct answer";
            lblOptions.Location = new Point(12, 208);
            lblOptions.AutoSize = true;
            lblOptions.ForeColor = Color.FromArgb(75, 85, 99);
            lblOptions.Name = "lblOptions";
            lblOptions.TabIndex = 6;
            // 
            // dgvOptions
            // 
            dgvOptions.Columns.AddRange(new DataGridViewColumn[] { colOptionsOptiontext, colOptionsCorrect });
            dgvOptions.AllowUserToAddRows = true;
            dgvOptions.AllowUserToDeleteRows = true;
            dgvOptions.ReadOnly = false;
            dgvOptions.MultiSelect = false;
            dgvOptions.RowHeadersVisible = false;
            dgvOptions.AutoGenerateColumns = false;
            dgvOptions.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOptions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOptions.BackgroundColor = Color.White;
            dgvOptions.BorderStyle = BorderStyle.None;
            dgvOptions.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvOptions.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvOptions.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvOptions.ColumnHeadersHeight = 38;
            dgvOptions.EnableHeadersVisualStyles = false;
            dgvOptions.GridColor = Color.FromArgb(229, 231, 235);
            dgvOptions.RowTemplate.Height = 32;
            dgvOptions.Location = new Point(12, 228);
            dgvOptions.Size = new Size(636, 290);
            dgvOptions.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvOptions.Name = "dgvOptions";
            dgvOptions.TabIndex = 7;
            dgvOptions.CurrentCellDirtyStateChanged += dgvOptions_CurrentCellDirtyStateChanged;
            dgvOptions.CellValueChanged += dgvOptions_CellValueChanged;
            dgvOptionsHeaderStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgvOptionsHeaderStyle.BackColor = Color.FromArgb(30, 41, 59);
            dgvOptionsHeaderStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvOptionsHeaderStyle.ForeColor = Color.White;
            dgvOptionsHeaderStyle.Padding = new Padding(8, 0, 0, 0);
            dgvOptionsHeaderStyle.SelectionBackColor = Color.FromArgb(30, 41, 59);
            dgvOptionsHeaderStyle.SelectionForeColor = Color.White;
            dgvOptionsHeaderStyle.WrapMode = DataGridViewTriState.False;
            dgvOptions.ColumnHeadersDefaultCellStyle = dgvOptionsHeaderStyle;
            dgvOptionsCellStyle.BackColor = Color.White;
            dgvOptionsCellStyle.Font = new Font("Segoe UI", 9.5F);
            dgvOptionsCellStyle.ForeColor = Color.FromArgb(31, 41, 55);
            dgvOptionsCellStyle.Padding = new Padding(8, 0, 0, 0);
            dgvOptionsCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgvOptionsCellStyle.SelectionForeColor = Color.FromArgb(17, 24, 39);
            dgvOptionsAltStyle.BackColor = Color.FromArgb(249, 250, 251);
            dgvOptionsAltStyle.Font = new Font("Segoe UI", 9.5F);
            dgvOptionsAltStyle.ForeColor = Color.FromArgb(31, 41, 55);
            dgvOptionsAltStyle.Padding = new Padding(8, 0, 0, 0);
            dgvOptionsAltStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgvOptionsAltStyle.SelectionForeColor = Color.FromArgb(17, 24, 39);
            dgvOptions.DefaultCellStyle = dgvOptionsCellStyle;
            dgvOptions.AlternatingRowsDefaultCellStyle = dgvOptionsAltStyle;
            // 
            // colOptionsOptiontext
            // 
            colOptionsOptiontext.HeaderText = "Option text";
            colOptionsOptiontext.Name = "colOptionsOptiontext";
            // 
            // colOptionsCorrect
            // 
            colOptionsCorrect.HeaderText = "Correct";
            colOptionsCorrect.Name = "colOptionsCorrect";
            colOptionsCorrect.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            colOptionsCorrect.Width = 70;
            // 
            // lblLocked
            // 
            lblLocked.AutoSize = true;
            lblLocked.Location = new Point(12, 556);
            lblLocked.ForeColor = Color.FromArgb(220, 38, 38);
            lblLocked.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblLocked.Text = "";
            lblLocked.Name = "lblLocked";
            lblLocked.TabIndex = 8;
            // 
            // btnSave
            // 
            btnSave.Text = "Save question";
            btnSave.Location = new Point(518, 546);
            btnSave.Size = new Size(130, 36);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.BackColor = Color.FromArgb(37, 99, 235);
            btnSave.ForeColor = Color.FromArgb(255, 255, 255);
            btnSave.Cursor = Cursors.Hand;
            btnSave.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSave.UseVisualStyleBackColor = false;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            btnSave.FlatAppearance.MouseDownBackColor = Color.FromArgb(30, 64, 175);
            btnSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSave.Name = "btnSave";
            btnSave.TabIndex = 9;
            btnSave.Click += btnSave_Click;
            // 
            // ManageQuestionsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Font = new Font("Segoe UI", 9F);
            ClientSize = new Size(1040, 660);
            MinimumSize = new Size(900, 560);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.White;
            Text = "Manage questions";
            Name = "ManageQuestionsForm";
            Controls.Add(pnlMain);
            Controls.Add(pnlLeft);
            Controls.Add(pnlTop);
            pnlTop.Controls.Add(lblExamTitle);
            pnlLeft.Controls.Add(dgvQuestions);
            pnlLeft.Controls.Add(pnlLeftButtons);
            pnlLeftButtons.Controls.Add(btnNew);
            pnlLeftButtons.Controls.Add(btnDeleteQuestion);
            pnlMain.Controls.Add(lblText);
            pnlMain.Controls.Add(txtQuestionText);
            pnlMain.Controls.Add(lblType);
            pnlMain.Controls.Add(cboType);
            pnlMain.Controls.Add(lblPoints);
            pnlMain.Controls.Add(numPoints);
            pnlMain.Controls.Add(lblOptions);
            pnlMain.Controls.Add(dgvOptions);
            pnlMain.Controls.Add(lblLocked);
            pnlMain.Controls.Add(btnSave);
            ((System.ComponentModel.ISupportInitialize)dgvQuestions).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvOptions).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlMain;
        private Panel pnlLeft;
        private Panel pnlTop;
        private Label lblExamTitle;
        private DataGridView dgvQuestions;
        private DataGridViewTextBoxColumn colQuestionsId;
        private DataGridViewTextBoxColumn colQuestionsNo;
        private DataGridViewTextBoxColumn colQuestionsQuestion;
        private DataGridViewTextBoxColumn colQuestionsType;
        private DataGridViewTextBoxColumn colQuestionsPoints;
        private Panel pnlLeftButtons;
        private Button btnNew;
        private Button btnDeleteQuestion;
        private Label lblText;
        private TextBox txtQuestionText;
        private Label lblType;
        private ComboBox cboType;
        private Label lblPoints;
        private NumericUpDown numPoints;
        private Label lblOptions;
        private DataGridView dgvOptions;
        private DataGridViewTextBoxColumn colOptionsOptiontext;
        private DataGridViewCheckBoxColumn colOptionsCorrect;
        private Label lblLocked;
        private Button btnSave;
    }
}
