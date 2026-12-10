using System.IO;
using Student_Management_System.Data;
using Student_Management_System.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Student_Management_System
{
    public partial class StudentForm : Form
    {
        public StudentForm()
        {
            InitializeComponent();
            LoadStudents();
        }

        private void LoadStudents()
        {
            dgvStudents.Rows.Clear();
            foreach (var student in StudentData.Students.Values)
            {
                dgvStudents.Rows.Add(
                    student.StudentID,
                    student.Name,
                    student.Level,
                    student.Department,
                    student.Status
                    );
            }
        }
        private void SearchStudents()
        {
            string keyword = txtSearch.Text.Trim().ToLower();
            dgvStudents.Rows.Clear();
            foreach (var student in StudentData.Students.Values)
            {
                if (student.StudentID.ToString().Contains(keyword) ||
                    student.Name.ToLower().Contains(keyword) ||
                    student.Department.ToLower().Contains(keyword)
                    )
                {
                    dgvStudents.Rows.Add(
                   student.StudentID,
                   student.Name,
                   student.Level,
                   student.Department,
                   student.Status
                   );
                }
            }
        }
        private void btnVeiwDetails_Click(object sender, EventArgs e)
        {
            if (dgvStudents.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a Student first. ");
                return;
            }
            int StudentID = Convert.ToInt32(dgvStudents.SelectedRows[0].Cells[0].Value);

            Student student = StudentData.Students[StudentID];

            MessageBox.Show(
            "Student ID: " + student.StudentID +
            "\nName: " + student.Name +
            "\nDepartment: " + student.Department +
            "\nLevel: " + student.Level +
            "\nStatus: " + student.Status,
            "Student Details"
            );
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvStudents.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a Student first. ");
                return;
            }
            int StudentID = Convert.ToInt32(dgvStudents.SelectedRows[0].Cells[0].Value);
            StudentData.Students.Remove(StudentID);
            StudentData.SaveStudents();

            MainForm mainForm = Application.OpenForms.OfType<MainForm>().FirstOrDefault();

            if (mainForm != null)
            {
                mainForm.UpdateDashboardData();
            }
            StudentData.AddHistory("Deleted student ID: " + StudentID);
            LoadStudents();
            MessageBox.Show("Student Delete Successfully.");


        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            SearchStudents();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            StudentData.LoadStudents();
            txtSearch.Clear();
            LoadStudents(); ;
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "CSV Files (*.csv) |*.csv";
                saveFileDialog.FileName = "Students.csv";
                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    using (StreamWriter writer = new StreamWriter(saveFileDialog.FileName))
                    {
                        writer.WriteLine("Student ID,Name,Department,Level,Status");
                        foreach (var student in StudentData.Students.Values)
                        {
                            writer.WriteLine(
                                $"{student.StudentID},{student.Name},{student.Department},{student.Level},{student.Status}"
                            );
                        }
                    }


                }
                MessageBox.Show("Data exported successfully");
            }
        }

        private void StudentForm_Load(object sender, EventArgs e)
        {

        }
    }
}
