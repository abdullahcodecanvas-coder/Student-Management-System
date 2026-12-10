using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Linq;
using Student_Management_System.Models;
using Student_Management_System.Data;

namespace Student_Management_System
{
    public partial class WaitingListForm : Form
    {
        public WaitingListForm()
        {
            InitializeComponent();

        }
        private void WaitingList_Load(object sender, EventArgs e)
        {
            LoadWaitingList();
        }

        private void LoadWaitingList()
        {
            dgvWaitingList.Rows.Clear();

            foreach (var student in StudentData.WaitingList)
            {
                dgvWaitingList.Rows.Add(
                    student.StudentID,
                    student.Name
                );
            }
        }
        private void btnAddToWaiting_Click(object sender, EventArgs e)
        {
            int studentID;

            if (!int.TryParse(txtStudentID.Text, out studentID))
            {
                MessageBox.Show("Please enter a valid Student ID.");
                return;
            }

            if (!StudentData.Students.ContainsKey(studentID))
            {
                MessageBox.Show("Student not found.");
                return;
            }

            Student student = StudentData.Students[studentID];

            foreach (Student waitingStudent in StudentData.WaitingList)
            {
                if (waitingStudent.StudentID == studentID)
                {
                    MessageBox.Show("Student is already in the waiting list.");
                    return;
                }
            }

            StudentData.WaitingList.Enqueue(student);
            StudentData.SaveWaitingList();
            MainForm mainForm = Application.OpenForms.OfType<MainForm>().FirstOrDefault();

            if (mainForm != null)
            {
                mainForm.UpdateWaitingCount();
            }

            StudentData.AddHistory("Add to waiting list:" +  studentID);

            LoadWaitingList();

            txtStudentID.Clear();

            MessageBox.Show("Student added to waiting list");
        }
        private void btnRemoveFromWaiting_Click(object sender, EventArgs e)
        {
            if (StudentData.WaitingList.Count == 0)
            {
                MessageBox.Show("Waiting List is empty.");
                return;
            }

            Student removedStudent = StudentData.WaitingList.Dequeue();
            StudentData.SaveWaitingList();
            MainForm mainForm = Application.OpenForms .OfType<MainForm>().FirstOrDefault();
            if (mainForm != null)
            {
                mainForm.UpdateWaitingCount();
            }

            StudentData.AddHistory("Removed from waiting list: " + removedStudent.Name);

            LoadWaitingList();

            MessageBox.Show(removedStudent.Name + " removed from waiting list.");
        }
    }
}
