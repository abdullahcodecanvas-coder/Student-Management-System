using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Student_Management_System.Models;
using Student_Management_System.Data;
using System.Linq;

namespace Student_Management_System
{
    public partial class AddStudentForm : Form
    {
        public AddStudentForm()
        {
            InitializeComponent();

            cmbLevel.Items.AddRange(new object[]
            {
             "1", "2", "3", "4"
            });

            cmbStatus.Items.AddRange(new object[]
            {
             "Active", "Wating", "Graduated"
            });


            cmbLevel.SelectedIndex = 0;
            cmbStatus.SelectedIndex = 0;
        }
        private void btnAddStudent_Click(object sender, EventArgs e)
        {
            int studentID;

            if (!int.TryParse(txtStudentID.Text, out studentID))
            {
                MessageBox.Show("Please enter a valid Student ID.");
                return;
            }

            if (StudentData.Students.ContainsKey(studentID))
            {
                MessageBox.Show("This Student ID already exists.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtStudentName.Text) ||
                string.IsNullOrWhiteSpace(txtDepartment.Text))
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            int level = Convert.ToInt32(cmbLevel.SelectedItem);

            Student newStudent = new Student(
                studentID,
                txtStudentName.Text.Trim(),
                txtDepartment.Text.Trim(),
                level,
                cmbStatus.SelectedItem.ToString()
            );

            StudentData.Students.Add(studentID, newStudent);
            StudentData.SaveStudents();

            MainForm mainForm = Application.OpenForms.OfType<MainForm>().FirstOrDefault();

            if (mainForm != null)
            {
                mainForm.UpdateDashboardData();
            }

            StudentData.AddHistory("Add a new student:" + newStudent.Name); // Stack

            MessageBox.Show("Student added successfully!");
        }

        private void AddStudentForm_Load(object sender, EventArgs e)
        {

        }

        private void lblDeparment_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void cmbLevel_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lblLevel_Click(object sender, EventArgs e)
        {

        }

        private void txtStudentName_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtDepartment_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
