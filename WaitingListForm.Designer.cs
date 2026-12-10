namespace Student_Management_System
{
    partial class WaitingListForm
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            lblTitle = new Label();
            dgvWaitingList = new DataGridView();
            colStudentID = new DataGridViewTextBoxColumn();
            colStudentName = new DataGridViewTextBoxColumn();
            btnAddToWaiting = new Button();
            btnRemoveFromWaiting = new Button();
            lblEnterID = new Label();
            txtStudentID = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvWaitingList).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitle.Location = new Point(22, 24);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(210, 46);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Waiting List";
            // 
            // dgvWaitingList
            // 
            dgvWaitingList.AllowUserToAddRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(37, 50, 71);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(96, 125, 107);
            dataGridViewCellStyle1.SelectionForeColor = Color.White;
            dgvWaitingList.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvWaitingList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvWaitingList.BackgroundColor = Color.FromArgb(30, 41, 59);
            dgvWaitingList.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(38, 54, 74);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(38, 54, 74);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvWaitingList.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvWaitingList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvWaitingList.Columns.AddRange(new DataGridViewColumn[] { colStudentID, colStudentName });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = Color.White;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(96, 125, 107);
            dataGridViewCellStyle3.SelectionForeColor = Color.White;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvWaitingList.DefaultCellStyle = dataGridViewCellStyle3;
            dgvWaitingList.EnableHeadersVisualStyles = false;
            dgvWaitingList.GridColor = Color.FromArgb(51, 65, 85);
            dgvWaitingList.Location = new Point(12, 141);
            dgvWaitingList.MultiSelect = false;
            dgvWaitingList.Name = "dgvWaitingList";
            dgvWaitingList.ReadOnly = true;
            dgvWaitingList.RowHeadersVisible = false;
            dgvWaitingList.RowHeadersWidth = 51;
            dgvWaitingList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvWaitingList.Size = new Size(878, 357);
            dgvWaitingList.TabIndex = 1;
            // 
            // colStudentID
            // 
            colStudentID.HeaderText = "Student ID";
            colStudentID.MinimumWidth = 6;
            colStudentID.Name = "colStudentID";
            colStudentID.ReadOnly = true;
            // 
            // colStudentName
            // 
            colStudentName.HeaderText = "Student Name";
            colStudentName.MinimumWidth = 6;
            colStudentName.Name = "colStudentName";
            colStudentName.ReadOnly = true;
            // 
            // btnAddToWaiting
            // 
            btnAddToWaiting.BackColor = Color.FromArgb(96, 125, 107);
            btnAddToWaiting.Cursor = Cursors.Hand;
            btnAddToWaiting.FlatAppearance.BorderSize = 0;
            btnAddToWaiting.FlatStyle = FlatStyle.Flat;
            btnAddToWaiting.ForeColor = Color.White;
            btnAddToWaiting.Location = new Point(366, 89);
            btnAddToWaiting.Name = "btnAddToWaiting";
            btnAddToWaiting.Size = new Size(180, 29);
            btnAddToWaiting.TabIndex = 2;
            btnAddToWaiting.Text = "Add to waiting list";
            btnAddToWaiting.UseVisualStyleBackColor = false;
            btnAddToWaiting.Click += btnAddToWaiting_Click;
            // 
            // btnRemoveFromWaiting
            // 
            btnRemoveFromWaiting.BackColor = Color.FromArgb(155, 61, 69);
            btnRemoveFromWaiting.Cursor = Cursors.Hand;
            btnRemoveFromWaiting.FlatAppearance.BorderSize = 0;
            btnRemoveFromWaiting.FlatStyle = FlatStyle.Flat;
            btnRemoveFromWaiting.Location = new Point(568, 89);
            btnRemoveFromWaiting.Name = "btnRemoveFromWaiting";
            btnRemoveFromWaiting.Size = new Size(216, 29);
            btnRemoveFromWaiting.TabIndex = 3;
            btnRemoveFromWaiting.Text = "Remove First Student";
            btnRemoveFromWaiting.UseVisualStyleBackColor = false;
            btnRemoveFromWaiting.Click += btnRemoveFromWaiting_Click;
            // 
            // lblEnterID
            // 
            lblEnterID.AutoSize = true;
            lblEnterID.BackColor = Color.Transparent;
            lblEnterID.Font = new Font("Segoe UI", 10F);
            lblEnterID.Location = new Point(22, 90);
            lblEnterID.Name = "lblEnterID";
            lblEnterID.Size = new Size(136, 23);
            lblEnterID.TabIndex = 4;
            lblEnterID.Text = "Enter Student ID";
            // 
            // txtStudentID
            // 
            txtStudentID.BackColor = Color.FromArgb(241, 245, 249);
            txtStudentID.BorderStyle = BorderStyle.FixedSingle;
            txtStudentID.Font = new Font("Segoe UI", 10F);
            txtStudentID.ForeColor = Color.FromArgb(17, 24, 39);
            txtStudentID.Location = new Point(169, 89);
            txtStudentID.Name = "txtStudentID";
            txtStudentID.Size = new Size(163, 30);
            txtStudentID.TabIndex = 5;
            // 
            // WaitingListForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(17, 24, 39);
            ClientSize = new Size(894, 606);
            Controls.Add(txtStudentID);
            Controls.Add(lblEnterID);
            Controls.Add(btnRemoveFromWaiting);
            Controls.Add(btnAddToWaiting);
            Controls.Add(dgvWaitingList);
            Controls.Add(lblTitle);
            ForeColor = Color.White;
            Name = "WaitingListForm";
            Text = "Waiting List Form";
            Load += WaitingList_Load;
            ((System.ComponentModel.ISupportInitialize)dgvWaitingList).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private DataGridView dgvWaitingList;
        private Button btnAddToWaiting;
        private Button btnRemoveFromWaiting;
        private DataGridViewTextBoxColumn colStudentID;
        private DataGridViewTextBoxColumn colStudentName;
        private Label lblEnterID;
        private TextBox txtStudentID;
    }
}