using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentCalculatorSystem
{
    public partial class AddStudentForm : Form
    {
        public AddStudentForm()
        {
            InitializeComponent();
        }

        private void btnSaveStudent_Click(object sender, EventArgs e)
        {
            string name = txtStudentName.Text.Trim();

            if (name == "")
            {
                MessageBox.Show("Please enter a student name.");
                return;
            }

            bool success = Database.DatabaseHelper.AddStudent(name);

            if (success)
            {
                MessageBox.Show("Student added successfully!");

                // Return to HomeForm and refresh list
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Error adding student.");
            }
        }
    }
}
