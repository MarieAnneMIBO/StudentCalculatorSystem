using System;
using System.Data.SQLite;
using System.Windows.Forms;

namespace StudentCalculatorSystem
{
    public partial class HomeForm : Form
    {
        public HomeForm()
        {
            InitializeComponent();
        }

        // ------------------------------------------
        // Load all students into the ListBox/ListView
        // ------------------------------------------
        private void LoadStudents()
        {
            listStudents.Items.Clear();

            using (var conn = new SQLiteConnection("Data Source=Database/student_system.db"))
            {
                conn.Open();

                string query = "SELECT Id, Name FROM Students";

                using (var cmd = new SQLiteCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int id = reader.GetInt32(0);
                        string name = reader.GetString(1);

                        listStudents.Items.Add(id + " - " + name);
                    }
                }
            }
        }

        // ------------------------------------------
        // Run LoadStudents when form loads
        // ------------------------------------------
        private void HomeForm_Load(object sender, EventArgs e)
        {
            LoadStudents();
        }

        // ---------------------------------------------------
        // Open AddStudentForm and refresh when it closes
        // ---------------------------------------------------
        private void btnAddStudent_Click(object sender, EventArgs e)
        {
            AddStudentForm add = new AddStudentForm();
            add.FormClosed += (s, args) => LoadStudents(); // Auto-refresh
            add.ShowDialog();
        }

        private void btnAddStudent_Click_1(object sender, EventArgs e)
        {
            AddStudentForm addForm = new AddStudentForm();

            if (addForm.ShowDialog() == DialogResult.OK)
            {
                LoadStudents(); // refresh list after saving
            }
        }

        private void listStudents_DoubleClick(object sender, EventArgs e)
        {
            if (listStudents.SelectedItem == null)
                return;

            // Selected item looks like "3 - Juan Dela Cruz"
            string selected = listStudents.SelectedItem.ToString();

            // Student ID is before the dash
            int studentId = int.Parse(selected.Split('-')[0].Trim());

            // Open GradeForm with this student ID
            GradeForm gradeForm = new GradeForm(studentId);
            gradeForm.Show();
            this.Hide();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
