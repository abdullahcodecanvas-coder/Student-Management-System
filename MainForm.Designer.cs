namespace Student_Management_System
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            pnlSidebarnel1 = new Panel();
            btnHistory = new Button();
            btnWatingList = new Button();
            lblTitle = new Label();
            btnAddStudent = new Button();
            btnStudents = new Button();
            btnDashboard = new Button();
            pnlContent = new Panel();
            lblRecentStudents = new Label();
            dgvStudents = new DataGridView();
            colID = new DataGridViewTextBoxColumn();
            colName = new DataGridViewTextBoxColumn();
            colDeparment = new DataGridViewTextBoxColumn();
            colLevel = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            pnlGraduated = new Panel();
            pictureBox3 = new PictureBox();
            lblGraduatedCount = new Label();
            lblGraduated = new Label();
            pnlWastingList = new Panel();
            pictureBox2 = new PictureBox();
            lblWaitingCount = new Label();
            lblWaitingList = new Label();
            pnlActiveStudents = new Panel();
            pictureBox1 = new PictureBox();
            lblActiveCount = new Label();
            lblActiveStudents = new Label();
            pnlTotalStudents = new Panel();
            picTotalStudents = new PictureBox();
            lblTotalCount = new Label();
            lblTotalStudents = new Label();
            lblWelcome = new Label();
            lblDashboard = new Label();
            pnlSidebarnel1.SuspendLayout();
            pnlContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).BeginInit();
            pnlGraduated.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            pnlWastingList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            pnlActiveStudents.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            pnlTotalStudents.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picTotalStudents).BeginInit();
            SuspendLayout();
            // 
            // pnlSidebarnel1
            // 
            pnlSidebarnel1.BackColor = Color.FromArgb(30, 41, 59);
            pnlSidebarnel1.Controls.Add(btnHistory);
            pnlSidebarnel1.Controls.Add(btnWatingList);
            pnlSidebarnel1.Controls.Add(lblTitle);
            pnlSidebarnel1.Controls.Add(btnAddStudent);
            pnlSidebarnel1.Controls.Add(btnStudents);
            pnlSidebarnel1.Controls.Add(btnDashboard);
            pnlSidebarnel1.Dock = DockStyle.Left;
            pnlSidebarnel1.Location = new Point(0, 0);
            pnlSidebarnel1.MaximumSize = new Size(200, 0);
            pnlSidebarnel1.Name = "pnlSidebarnel1";
            pnlSidebarnel1.Size = new Size(170, 653);
            pnlSidebarnel1.TabIndex = 0;
            // 
            // btnHistory
            // 
            btnHistory.BackColor = Color.FromArgb(30, 41, 59);
            btnHistory.FlatStyle = FlatStyle.Flat;
            btnHistory.ForeColor = Color.White;
            btnHistory.Location = new Point(0, 256);
            btnHistory.Margin = new Padding(3, 3, 3, 10);
            btnHistory.Name = "btnHistory";
            btnHistory.Size = new Size(190, 40);
            btnHistory.TabIndex = 5;
            btnHistory.Text = "History";
            btnHistory.TextAlign = ContentAlignment.MiddleLeft;
            btnHistory.UseVisualStyleBackColor = false;
            btnHistory.Click += btnHistory_Click;
            // 
            // btnWatingList
            // 
            btnWatingList.BackColor = Color.FromArgb(30, 41, 59);
            btnWatingList.FlatStyle = FlatStyle.Flat;
            btnWatingList.ForeColor = Color.White;
            btnWatingList.Location = new Point(0, 309);
            btnWatingList.Margin = new Padding(3, 3, 3, 10);
            btnWatingList.Name = "btnWatingList";
            btnWatingList.Size = new Size(190, 40);
            btnWatingList.TabIndex = 4;
            btnWatingList.Text = "WaitingList";
            btnWatingList.TextAlign = ContentAlignment.MiddleLeft;
            btnWatingList.UseVisualStyleBackColor = false;
            btnWatingList.Click += btnWatingList_Click;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(0, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(176, 25);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "STUDENT SYSTEM";
            // 
            // btnAddStudent
            // 
            btnAddStudent.BackColor = Color.FromArgb(30, 41, 59);
            btnAddStudent.FlatStyle = FlatStyle.Flat;
            btnAddStudent.ForeColor = Color.White;
            btnAddStudent.Location = new Point(0, 203);
            btnAddStudent.Margin = new Padding(3, 3, 3, 10);
            btnAddStudent.Name = "btnAddStudent";
            btnAddStudent.Size = new Size(190, 40);
            btnAddStudent.TabIndex = 3;
            btnAddStudent.Text = "AddStudent";
            btnAddStudent.TextAlign = ContentAlignment.MiddleLeft;
            btnAddStudent.UseVisualStyleBackColor = false;
            btnAddStudent.Click += btnAddStudent_Click;
            // 
            // btnStudents
            // 
            btnStudents.BackColor = Color.FromArgb(30, 41, 59);
            btnStudents.FlatStyle = FlatStyle.Flat;
            btnStudents.ForeColor = Color.White;
            btnStudents.Location = new Point(0, 150);
            btnStudents.Margin = new Padding(3, 3, 3, 10);
            btnStudents.Name = "btnStudents";
            btnStudents.Size = new Size(190, 40);
            btnStudents.TabIndex = 2;
            btnStudents.Text = "Students";
            btnStudents.TextAlign = ContentAlignment.MiddleLeft;
            btnStudents.UseVisualStyleBackColor = false;
            btnStudents.Click += btnStudents_Click;
            // 
            // btnDashboard
            // 
            btnDashboard.BackColor = Color.FromArgb(30, 41, 59);
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.ForeColor = Color.White;
            btnDashboard.Location = new Point(0, 97);
            btnDashboard.Margin = new Padding(3, 3, 3, 10);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(190, 40);
            btnDashboard.TabIndex = 1;
            btnDashboard.Text = "Dashboard";
            btnDashboard.TextAlign = ContentAlignment.MiddleLeft;
            btnDashboard.UseVisualStyleBackColor = false;
            btnDashboard.Click += btnDashboard_Click;
            // 
            // pnlContent
            // 
            pnlContent.AutoSize = true;
            pnlContent.Controls.Add(lblRecentStudents);
            pnlContent.Controls.Add(dgvStudents);
            pnlContent.Controls.Add(pnlGraduated);
            pnlContent.Controls.Add(pnlWastingList);
            pnlContent.Controls.Add(pnlActiveStudents);
            pnlContent.Controls.Add(pnlTotalStudents);
            pnlContent.Controls.Add(lblWelcome);
            pnlContent.Controls.Add(lblDashboard);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Font = new Font("Segoe UI", 9F);
            pnlContent.Location = new Point(170, 0);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(912, 653);
            pnlContent.TabIndex = 1;
            pnlContent.Paint += pnlContent_Paint;
            // 
            // lblRecentStudents
            // 
            lblRecentStudents.AutoSize = true;
            lblRecentStudents.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblRecentStudents.ForeColor = Color.White;
            lblRecentStudents.Location = new Point(30, 256);
            lblRecentStudents.Name = "lblRecentStudents";
            lblRecentStudents.Size = new Size(166, 28);
            lblRecentStudents.TabIndex = 7;
            lblRecentStudents.Text = "Recent Students";
            // 
            // dgvStudents
            // 
            dataGridViewCellStyle1.BackColor = Color.FromArgb(37, 50, 71);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(96, 125, 107);
            dataGridViewCellStyle1.SelectionForeColor = Color.White;
            dgvStudents.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStudents.BackgroundColor = Color.FromArgb(30, 41, 59);
            dgvStudents.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(38, 54, 74);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(38, 54, 74);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvStudents.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStudents.Columns.AddRange(new DataGridViewColumn[] { colID, colName, colDeparment, colLevel, colStatus });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = Color.White;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(96, 125, 107);
            dataGridViewCellStyle3.SelectionForeColor = Color.White;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvStudents.DefaultCellStyle = dataGridViewCellStyle3;
            dgvStudents.EnableHeadersVisualStyles = false;
            dgvStudents.GridColor = Color.FromArgb(51, 65, 85);
            dgvStudents.Location = new Point(30, 294);
            dgvStudents.Name = "dgvStudents";
            dgvStudents.ReadOnly = true;
            dgvStudents.RowHeadersVisible = false;
            dgvStudents.RowHeadersWidth = 51;
            dgvStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStudents.Size = new Size(850, 300);
            dgvStudents.TabIndex = 6;
            // 
            // colID
            // 
            colID.HeaderText = " Student ID";
            colID.MinimumWidth = 6;
            colID.Name = "colID";
            colID.ReadOnly = true;
            // 
            // colName
            // 
            colName.HeaderText = "Student Name";
            colName.MinimumWidth = 6;
            colName.Name = "colName";
            colName.ReadOnly = true;
            // 
            // colDeparment
            // 
            colDeparment.HeaderText = "Deparment";
            colDeparment.MinimumWidth = 6;
            colDeparment.Name = "colDeparment";
            colDeparment.ReadOnly = true;
            // 
            // colLevel
            // 
            colLevel.HeaderText = "Level";
            colLevel.MinimumWidth = 6;
            colLevel.Name = "colLevel";
            colLevel.ReadOnly = true;
            // 
            // colStatus
            // 
            colStatus.HeaderText = "Status";
            colStatus.MinimumWidth = 6;
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            // 
            // pnlGraduated
            // 
            pnlGraduated.BackColor = Color.FromArgb(30, 41, 59);
            pnlGraduated.Controls.Add(pictureBox3);
            pnlGraduated.Controls.Add(lblGraduatedCount);
            pnlGraduated.Controls.Add(lblGraduated);
            pnlGraduated.ForeColor = Color.White;
            pnlGraduated.Location = new Point(682, 127);
            pnlGraduated.Name = "pnlGraduated";
            pnlGraduated.Size = new Size(191, 133);
            pnlGraduated.TabIndex = 5;
            // 
            // pictureBox3
            // 
            pictureBox3.BackColor = Color.Transparent;
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(79, 4);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(35, 35);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 3;
            pictureBox3.TabStop = false;
            // 
            // lblGraduatedCount
            // 
            lblGraduatedCount.AutoSize = true;
            lblGraduatedCount.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblGraduatedCount.Location = new Point(76, 66);
            lblGraduatedCount.Name = "lblGraduatedCount";
            lblGraduatedCount.Size = new Size(40, 46);
            lblGraduatedCount.TabIndex = 1;
            lblGraduatedCount.Text = "0";
            // 
            // lblGraduated
            // 
            lblGraduated.AutoSize = true;
            lblGraduated.Location = new Point(57, 45);
            lblGraduated.Name = "lblGraduated";
            lblGraduated.Size = new Size(79, 20);
            lblGraduated.TabIndex = 0;
            lblGraduated.Text = "Graduated";
            lblGraduated.Click += lblGraduated_Click;
            // 
            // pnlWastingList
            // 
            pnlWastingList.BackColor = Color.FromArgb(30, 41, 59);
            pnlWastingList.Controls.Add(pictureBox2);
            pnlWastingList.Controls.Add(lblWaitingCount);
            pnlWastingList.Controls.Add(lblWaitingList);
            pnlWastingList.ForeColor = Color.White;
            pnlWastingList.Location = new Point(462, 127);
            pnlWastingList.Name = "pnlWastingList";
            pnlWastingList.Size = new Size(191, 133);
            pnlWastingList.TabIndex = 4;
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.Transparent;
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(79, 4);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(25, 25);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 3;
            pictureBox2.TabStop = false;
            // 
            // lblWaitingCount
            // 
            lblWaitingCount.AutoSize = true;
            lblWaitingCount.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblWaitingCount.Location = new Point(75, 66);
            lblWaitingCount.Name = "lblWaitingCount";
            lblWaitingCount.Size = new Size(40, 46);
            lblWaitingCount.TabIndex = 1;
            lblWaitingCount.Text = "0";
            // 
            // lblWaitingList
            // 
            lblWaitingList.AutoSize = true;
            lblWaitingList.Location = new Point(54, 45);
            lblWaitingList.Name = "lblWaitingList";
            lblWaitingList.Size = new Size(86, 20);
            lblWaitingList.TabIndex = 0;
            lblWaitingList.Text = "Waiting List";
            // 
            // pnlActiveStudents
            // 
            pnlActiveStudents.BackColor = Color.FromArgb(30, 41, 59);
            pnlActiveStudents.Controls.Add(pictureBox1);
            pnlActiveStudents.Controls.Add(lblActiveCount);
            pnlActiveStudents.Controls.Add(lblActiveStudents);
            pnlActiveStudents.ForeColor = Color.White;
            pnlActiveStudents.Location = new Point(242, 127);
            pnlActiveStudents.Name = "pnlActiveStudents";
            pnlActiveStudents.Size = new Size(191, 133);
            pnlActiveStudents.TabIndex = 3;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(79, 4);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(35, 35);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 8;
            pictureBox1.TabStop = false;
            // 
            // lblActiveCount
            // 
            lblActiveCount.AutoSize = true;
            lblActiveCount.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblActiveCount.Location = new Point(79, 66);
            lblActiveCount.Name = "lblActiveCount";
            lblActiveCount.Size = new Size(40, 46);
            lblActiveCount.TabIndex = 1;
            lblActiveCount.Text = "0";
            // 
            // lblActiveStudents
            // 
            lblActiveStudents.AutoSize = true;
            lblActiveStudents.Location = new Point(44, 45);
            lblActiveStudents.Name = "lblActiveStudents";
            lblActiveStudents.Size = new Size(111, 20);
            lblActiveStudents.TabIndex = 0;
            lblActiveStudents.Text = "Active Students";
            // 
            // pnlTotalStudents
            // 
            pnlTotalStudents.BackColor = Color.FromArgb(30, 41, 59);
            pnlTotalStudents.Controls.Add(picTotalStudents);
            pnlTotalStudents.Controls.Add(lblTotalCount);
            pnlTotalStudents.Controls.Add(lblTotalStudents);
            pnlTotalStudents.ForeColor = Color.White;
            pnlTotalStudents.Location = new Point(26, 127);
            pnlTotalStudents.Name = "pnlTotalStudents";
            pnlTotalStudents.Size = new Size(191, 133);
            pnlTotalStudents.TabIndex = 2;
            // 
            // picTotalStudents
            // 
            picTotalStudents.BackColor = Color.Transparent;
            picTotalStudents.Image = (Image)resources.GetObject("picTotalStudents.Image");
            picTotalStudents.Location = new Point(79, 4);
            picTotalStudents.Name = "picTotalStudents";
            picTotalStudents.Size = new Size(35, 35);
            picTotalStudents.SizeMode = PictureBoxSizeMode.Zoom;
            picTotalStudents.TabIndex = 2;
            picTotalStudents.TabStop = false;
            // 
            // lblTotalCount
            // 
            lblTotalCount.AutoSize = true;
            lblTotalCount.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTotalCount.Location = new Point(74, 66);
            lblTotalCount.Name = "lblTotalCount";
            lblTotalCount.Size = new Size(40, 46);
            lblTotalCount.TabIndex = 1;
            lblTotalCount.Text = "0";
            // 
            // lblTotalStudents
            // 
            lblTotalStudents.AutoSize = true;
            lblTotalStudents.Location = new Point(44, 45);
            lblTotalStudents.Name = "lblTotalStudents";
            lblTotalStudents.Size = new Size(103, 20);
            lblTotalStudents.TabIndex = 0;
            lblTotalStudents.Text = "Total Students";
            lblTotalStudents.Click += lblTotalStudents_Click;
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 9F);
            lblWelcome.ForeColor = Color.FromArgb(148, 163, 184);
            lblWelcome.Location = new Point(30, 70);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(279, 20);
            lblWelcome.TabIndex = 1;
            lblWelcome.Text = "Welcome to Student Managemnt System";
            // 
            // lblDashboard
            // 
            lblDashboard.AutoSize = true;
            lblDashboard.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblDashboard.ForeColor = Color.White;
            lblDashboard.Location = new Point(30, 30);
            lblDashboard.Name = "lblDashboard";
            lblDashboard.Size = new Size(157, 37);
            lblDashboard.TabIndex = 0;
            lblDashboard.Text = "Dashboard";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(17, 24, 39);
            ClientSize = new Size(1082, 653);
            Controls.Add(pnlContent);
            Controls.Add(pnlSidebarnel1);
            Location = new Point(15, 100);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "\tStudent Management System";
            pnlSidebarnel1.ResumeLayout(false);
            pnlSidebarnel1.PerformLayout();
            pnlContent.ResumeLayout(false);
            pnlContent.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).EndInit();
            pnlGraduated.ResumeLayout(false);
            pnlGraduated.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            pnlWastingList.ResumeLayout(false);
            pnlWastingList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            pnlActiveStudents.ResumeLayout(false);
            pnlActiveStudents.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            pnlTotalStudents.ResumeLayout(false);
            pnlTotalStudents.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picTotalStudents).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlSidebarnel1;
        private Label lblTitle;
        private Button btnDashboard;
        private Button btnStudents;
        private Button btnAddStudent;
        private Button btnWatingList;
        private Button btnHistory;
        private Panel pnlContent;
        private Label lblDashboard;
        private Label lblWelcome;
        private Panel pnlTotalStudents;
        private Label lblTotalStudents;
        private Label lblTotalCount;
        private Panel pnlActiveStudents;
        private Label lblActiveCount;
        private Label lblActiveStudents;
        private Panel pnlWastingList;
        private Label lblWaitingCount;
        private Label lblWaitingList;
        private Panel pnlGraduated;
        private Label lblGraduatedCount;
        private Label lblGraduated;
        private DataGridView dgvStudents;
        private Label label3;
        private Label lblRecentStudents;
        private DataGridViewTextBoxColumn colID;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colDeparment;
        private DataGridViewTextBoxColumn colLevel;
        private DataGridViewTextBoxColumn colStatus;
        private PictureBox picTotalStudents;
        private PictureBox pictureBox1;
        private PictureBox pictureBox3;
        private PictureBox pictureBox2;
    }
}
