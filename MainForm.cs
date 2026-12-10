using Student_Management_System;
using Student_Management_System.Data;
using Student_Management_System.Models;
using System.Linq;
namespace Student_Management_System
 
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            StudentData.LoadStudents();
            StudentData.LoadWaitingList();
            StudentData.LoadHistory();
            lblTotalCount.Text = StudentData.Students.Count.ToString();
            lblActiveCount.Text = StudentData.Students.Values.Count(s => s.Status == "Active").ToString();
            lblWaitingCount.Text = StudentData.WaitingList.Count.ToString();
            lblGraduatedCount.Text = StudentData.Students.Values.Count(s => s.Status == "Graduated").ToString();
            LoadRecentStudents();

            foreach (Control control in pnlContent.Controls)
            {
                dashboardControls.Add(control);
            }
        }
        private List<Control> dashboardControls = new List<Control>();
        private void LoadRecentStudents()
        {
            dgvStudents.Rows.Clear();

            foreach (var student in StudentData.Students.Values)
            {
                dgvStudents.Rows.Add(
                    student.StudentID,
                    student.Name,
                    student.Department,
                    student.Level,
                    student.Status
                );
            }
        }

        private void OpenForm(Form ChildForm)
        {
            pnlContent.Controls.Clear();
            ChildForm.TopLevel = false;
            ChildForm.FormBorderStyle = FormBorderStyle.None;
            ChildForm.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(ChildForm);
            ChildForm.Show();


        }
        public void UpdateWaitingCount()
        {
            lblWaitingCount.Text = StudentData.WaitingList.Count.ToString();
        }
        public void UpdateDashboardData()
        {
            lblTotalCount.Text = StudentData.Students.Count.ToString();
            lblActiveCount.Text = StudentData.Students.Values.Count(s => s.Status == "Active").ToString();
            lblWaitingCount.Text = StudentData.WaitingList.Count.ToString();
            lblGraduatedCount.Text = StudentData.Students.Values.Count(s => s.Status == "Graduated").ToString();
            LoadRecentStudents();
        }
        private void lblDashboard_Click(object sender, EventArgs e)
        {

        }

        private void lblGraduated_Click(object sender, EventArgs e)
        {

        }

        private void pnlContent_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnStudents_Click(object sender, EventArgs e)
        {
            OpenForm(new StudentForm());
        }

        private void btnAddStudent_Click(object sender, EventArgs e)
        {
            OpenForm(new AddStudentForm());
        }

        private void btnWatingList_Click(object sender, EventArgs e)
        {
            OpenForm(new WaitingListForm());
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            OpenForm(new HistoryForm());
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            pnlContent.Controls.Clear();

            foreach (Control control in dashboardControls)
            {
                pnlContent.Controls.Add(control);
            }
        }

        private void lblTotalStudents_Click(object sender, EventArgs e)
        {

        }
    }
}
