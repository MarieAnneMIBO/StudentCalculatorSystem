using System;
using System.Drawing;
using System.Windows.Forms;

namespace StudentCalculatorSystem
{
    public class GradeForm : Form
    {
        private int studentId;

        // 8 subjects × 4 quarters
        TextBox[,] grades = new TextBox[8, 4];
        TextBox[] subjectAve = new TextBox[8];
        TextBox finalAve;

        string[] subjects =
        {
            "Math", "English", "Science", "Filipino",
            "AP", "TLE", "MAPEH", "Values"
        };

        public GradeForm(int id)
        {
            studentId = id;

            this.Text = "Grade Form";
            this.Size = new Size(950, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.BackColor = Color.LightSteelBlue;

            BuildUI();
        }

        private void BuildUI()
        {
            Label title = new Label();
            title.Text = "Grades for Student ID: " + studentId;
            title.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            title.Location = new Point(20, 10);
            title.AutoSize = true;
            Controls.Add(title);

            int y = 70;

            // Build subject grade inputs
            for (int s = 0; s < subjects.Length; s++)
            {
                Label lbl = new Label();
                lbl.Text = subjects[s];
                lbl.Location = new Point(20, y + 5);
                lbl.Size = new Size(100, 25);
                Controls.Add(lbl);

                for (int q = 0; q < 4; q++)
                {
                    grades[s, q] = new TextBox();
                    grades[s, q].Location = new Point(130 + q * 80, y);
                    grades[s, q].Size = new Size(70, 25);
                    grades[s, q].BackColor = Color.White;
                    grades[s, q].TextChanged += AutoCalculate;
                    Controls.Add(grades[s, q]);
                }

                // Subject Average
                subjectAve[s] = new TextBox();
                subjectAve[s].Location = new Point(470, y);
                subjectAve[s].Size = new Size(70, 25);
                subjectAve[s].BackColor = Color.LightYellow;
                subjectAve[s].ReadOnly = true;
                Controls.Add(subjectAve[s]);

                y += 35;
            }

            // Final Average Label
            Label lblFinal = new Label();
            lblFinal.Text = "Final Average";
            lblFinal.Location = new Point(20, y + 20);
            lblFinal.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblFinal.Size = new Size(140, 25);
            Controls.Add(lblFinal);

            // Final Average Textbox
            finalAve = new TextBox();
            finalAve.Location = new Point(160, y + 20);
            finalAve.Size = new Size(100, 30);
            finalAve.BackColor = Color.Gold;
            finalAve.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            finalAve.ReadOnly = true;
            Controls.Add(finalAve);

            // Back Button
            Button btnBack = new Button();
            btnBack.Text = "Back";
            btnBack.BackColor = Color.RoyalBlue;
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(800, 550);
            btnBack.Size = new Size(120, 40);
            btnBack.Click += (s, e) =>
            {
                HomeForm home = new HomeForm();
                home.Show();
                this.Close();
            };
            Controls.Add(btnBack);
        }

        private double Safe(string t)
        {
            if (double.TryParse(t, out double val))
                return val;
            return 0;
        }

        // Auto calculating
        private void AutoCalculate(object sender, EventArgs e)
        {
            double totalFinal = 0;

            for (int s = 0; s < 8; s++)
            {
                double q1 = Safe(grades[s, 0].Text);
                double q2 = Safe(grades[s, 1].Text);
                double q3 = Safe(grades[s, 2].Text);
                double q4 = Safe(grades[s, 3].Text);

                double ave = (q1 + q2 + q3 + q4) / 4;

                subjectAve[s].Text = ave.ToString("0.00");

                totalFinal += ave;
            }

            finalAve.Text = (totalFinal / 8).ToString("0.00");
        }
    }
}

