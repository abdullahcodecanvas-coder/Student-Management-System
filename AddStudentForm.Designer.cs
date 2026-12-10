namespace Student_Management_System
{
    partial class AddStudentForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblStudentID = new Label();
            txtStudentID = new TextBox();
            txtDepartment = new TextBox();
            txtStudentName = new TextBox();
            lblStudentName = new Label();
            lblDeparment = new Label();
            lblLevel = new Label();
            lblStatus = new Label();
            cmbLevel = new ComboBox();
            cmbStatus = new ComboBox();
            btnAddStudent = new Button();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            label1 = new Label();
            lblDescription = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(12, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(268, 41);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Add New Student";
            // 
            // lblStudentID
            // 
            lblStudentID.AutoSize = true;
            lblStudentID.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblStudentID.ForeColor = Color.White;
            lblStudentID.Location = new Point(12, 81);
            lblStudentID.MaximumSize = new Size(200, 200);
            lblStudentID.Name = "lblStudentID";
            lblStudentID.Size = new Size(113, 28);
            lblStudentID.TabIndex = 2;
            lblStudentID.Text = "Student ID";
            // 
            // txtStudentID
            // 
            txtStudentID.BackColor = Color.FromArgb(241, 245, 249);
            txtStudentID.BorderStyle = BorderStyle.FixedSingle;
            txtStudentID.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            txtStudentID.ForeColor = Color.FromArgb(17, 24, 39);
            txtStudentID.Location = new Point(166, 79);
            txtStudentID.Name = "txtStudentID";
            txtStudentID.Size = new Size(180, 30);
            txtStudentID.TabIndex = 3;
            // 
            // txtDepartment
            // 
            txtDepartment.BackColor = Color.FromArgb(241, 245, 249);
            txtDepartment.BorderStyle = BorderStyle.FixedSingle;
            txtDepartment.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            txtDepartment.ForeColor = Color.FromArgb(17, 24, 39);
            txtDepartment.Location = new Point(166, 187);
            txtDepartment.Name = "txtDepartment";
            txtDepartment.Size = new Size(180, 30);
            txtDepartment.TabIndex = 4;
            txtDepartment.TextChanged += txtDepartment_TextChanged;
            // 
            // txtStudentName
            // 
            txtStudentName.BackColor = Color.FromArgb(241, 245, 249);
            txtStudentName.BorderStyle = BorderStyle.FixedSingle;
            txtStudentName.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            txtStudentName.ForeColor = Color.FromArgb(17, 24, 39);
            txtStudentName.Location = new Point(166, 133);
            txtStudentName.Name = "txtStudentName";
            txtStudentName.Size = new Size(180, 30);
            txtStudentName.TabIndex = 7;
            txtStudentName.TextChanged += txtStudentName_TextChanged;
            // 
            // lblStudentName
            // 
            lblStudentName.AutoSize = true;
            lblStudentName.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblStudentName.ForeColor = Color.White;
            lblStudentName.Location = new Point(12, 133);
            lblStudentName.MaximumSize = new Size(200, 200);
            lblStudentName.Name = "lblStudentName";
            lblStudentName.Size = new Size(148, 28);
            lblStudentName.TabIndex = 8;
            lblStudentName.Text = "Student Name";
            // 
            // lblDeparment
            // 
            lblDeparment.AutoSize = true;
            lblDeparment.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblDeparment.ForeColor = Color.White;
            lblDeparment.Location = new Point(12, 184);
            lblDeparment.MaximumSize = new Size(200, 200);
            lblDeparment.Name = "lblDeparment";
            lblDeparment.Size = new Size(127, 28);
            lblDeparment.TabIndex = 9;
            lblDeparment.Text = "Department";
            lblDeparment.Click += lblDeparment_Click;
            // 
            // lblLevel
            // 
            lblLevel.AutoSize = true;
            lblLevel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblLevel.ForeColor = Color.White;
            lblLevel.Location = new Point(12, 235);
            lblLevel.MaximumSize = new Size(200, 200);
            lblLevel.Name = "lblLevel";
            lblLevel.Size = new Size(61, 28);
            lblLevel.TabIndex = 10;
            lblLevel.Text = "Level";
            lblLevel.Click += lblLevel_Click;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblStatus.ForeColor = Color.White;
            lblStatus.Location = new Point(12, 297);
            lblStatus.MaximumSize = new Size(200, 200);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(71, 28);
            lblStatus.TabIndex = 11;
            lblStatus.Text = "Status";
            // 
            // cmbLevel
            // 
            cmbLevel.BackColor = Color.FromArgb(241, 245, 249);
            cmbLevel.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLevel.FlatStyle = FlatStyle.Flat;
            cmbLevel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            cmbLevel.ForeColor = Color.FromArgb(17, 24, 39);
            cmbLevel.FormattingEnabled = true;
            cmbLevel.Location = new Point(166, 237);
            cmbLevel.Name = "cmbLevel";
            cmbLevel.Size = new Size(180, 31);
            cmbLevel.TabIndex = 12;
            cmbLevel.SelectedIndexChanged += cmbLevel_SelectedIndexChanged;
            // 
            // cmbStatus
            // 
            cmbStatus.BackColor = Color.FromArgb(241, 245, 249);
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.FlatStyle = FlatStyle.Flat;
            cmbStatus.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            cmbStatus.ForeColor = Color.FromArgb(17, 24, 39);
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Location = new Point(166, 294);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(180, 31);
            cmbStatus.TabIndex = 13;
            // 
            // btnAddStudent
            // 
            btnAddStudent.BackColor = Color.FromArgb(96, 125, 107);
            btnAddStudent.Cursor = Cursors.Hand;
            btnAddStudent.FlatAppearance.BorderColor = Color.FromArgb(120, 144, 128);
            btnAddStudent.FlatAppearance.BorderSize = 0;
            btnAddStudent.FlatStyle = FlatStyle.Flat;
            btnAddStudent.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnAddStudent.ForeColor = Color.White;
            btnAddStudent.Location = new Point(75, 360);
            btnAddStudent.Name = "btnAddStudent";
            btnAddStudent.Size = new Size(160, 42);
            btnAddStudent.TabIndex = 14;
            btnAddStudent.Text = "Add Student";
            btnAddStudent.UseVisualStyleBackColor = false;
            btnAddStudent.Click += btnAddStudent_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.Image = Properties.Resources.young_people_row_with_thumbs_up;
            pictureBox1.InitialImage = null;
            pictureBox1.Location = new Point(528, 59);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(354, 308);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 15;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.add_user;
            pictureBox2.Location = new Point(286, 12);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(40, 40);
            pictureBox2.TabIndex = 16;
            pictureBox2.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(527, 37);
            label1.Name = "label1";
            label1.Size = new Size(355, 30);
            label1.TabIndex = 17;
            label1.Text = "Welcome to Student Managment";
            // 
            // lblDescription
            // 
            lblDescription.Font = new Font("Segoe UI", 10F);
            lblDescription.ForeColor = Color.White;
            lblDescription.Location = new Point(548, 360);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(316, 46);
            lblDescription.TabIndex = 18;
            lblDescription.Text = "Everything you need to manage students in one place";
            lblDescription.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // AddStudentForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(17, 24, 39);
            ClientSize = new Size(894, 606);
            Controls.Add(lblDescription);
            Controls.Add(label1);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            Controls.Add(btnAddStudent);
            Controls.Add(cmbStatus);
            Controls.Add(cmbLevel);
            Controls.Add(lblStatus);
            Controls.Add(lblLevel);
            Controls.Add(lblDeparment);
            Controls.Add(lblStudentName);
            Controls.Add(txtStudentName);
            Controls.Add(txtDepartment);
            Controls.Add(txtStudentID);
            Controls.Add(lblStudentID);
            Controls.Add(lblTitle);
            Name = "AddStudentForm";
            Text = "Add Student Form";
            Load += AddStudentForm_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lblTitle;
        private Label lblStudentID;
        private TextBox txtStudentID;
        private TextBox txtDepartment;
        private TextBox txtStudentName;
        private Label lblStudentName;
        private Label lblDeparment;
        private Label lblLevel;
        private Label lblStatus;
        private ComboBox cmbLevel;
        private ComboBox cmbStatus;
        private Button btnAddStudent;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private Label label1;
        private Label lblDescription;
    }
}