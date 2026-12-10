using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Student_Management_System.Data;


namespace Student_Management_System
{
    public partial class HistoryForm : Form
    {
        public HistoryForm()
        {
            InitializeComponent();
            LoadHistory();
        }

        private void LoadHistory()
        {
            dgvHistory.Rows.Clear();
            foreach (var item in StudentData.History)
            {
                dgvHistory.Rows.Add(
                    "Activity",
                    item.action,
                   item.Date.ToString("dd/MM/yyyy hh:mm:ss tt")

                    );
            }
        }
        private void btnClearHistory_Click(object sender, EventArgs e)
        {
            StudentData.History.Clear();
            StudentData.SaveHistory();
            LoadHistory();
            MessageBox.Show("History cleared successfully!");
        }

        private void HistoryForm_Load(object sender, EventArgs e)
        {

        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }
    }
}
