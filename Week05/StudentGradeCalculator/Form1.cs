using System;
using System.Drawing;
using System.Windows.Forms;

namespace StudentGradeCalculator
{
    public partial class Form1 : Form
    {
        private TextBox txtName;
        private TextBox txtQuiz;
        private TextBox txtMidterm;
        private TextBox txtFinal;
        private Button btnCalculate;
        private Label lblTotal;
        private Label lblGrade;

        public Form1()
        {
            InitializeComponent();
            SetupUI();
        }

        private void SetupUI()
        {
            this.Text = "Student Grade Calculator";
            this.Size = new Size(380, 340);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 10F);

            Label l1 = new Label { Text = "Student Name:", Location = new Point(25, 25), AutoSize = true };
            txtName = new TextBox { Name = "txtName", Location = new Point(150, 22), Width = 180 };

            Label l2 = new Label { Text = "Quiz (0-20):", Location = new Point(25, 65), AutoSize = true };
            txtQuiz = new TextBox { Name = "txtQuiz", Location = new Point(150, 62), Width = 180 };

            Label l3 = new Label { Text = "Midterm (0-30):", Location = new Point(25, 105), AutoSize = true };
            txtMidterm = new TextBox { Name = "txtMidterm", Location = new Point(150, 102), Width = 180 };

            Label l4 = new Label { Text = "Final (0-50):", Location = new Point(25, 145), AutoSize = true };
            txtFinal = new TextBox { Name = "txtFinal", Location = new Point(150, 142), Width = 180 };

            btnCalculate = new Button
            {
                Name = "btnCalculate",
                Text = "Calculate Grade",
                Location = new Point(150, 185),
                Width = 180,
                Height = 35
            };
            btnCalculate.Click += btnCalculate_Click;

            lblTotal = new Label { Name = "lblTotal", Text = "Total: -", Location = new Point(25, 235), AutoSize = true, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
            lblGrade = new Label { Name = "lblGrade", Text = "Grade: -", Location = new Point(25, 265), AutoSize = true, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };

            this.Controls.AddRange(new Control[] { l1, txtName, l2, txtQuiz, l3, txtMidterm, l4, txtFinal, btnCalculate, lblTotal, lblGrade });
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Please enter the student name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!double.TryParse(txtQuiz.Text, out double quiz) ||
                !double.TryParse(txtMidterm.Text, out double midterm) ||
                !double.TryParse(txtFinal.Text, out double finalExam))
            {
                MessageBox.Show("Please enter valid numeric values for Quiz, Midterm, and Final.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (quiz < 0 || quiz > 100 || midterm < 0 || midterm > 100 || finalExam < 0 || finalExam > 100)
            {
                MessageBox.Show("Marks cannot be negative or greater than 100.", "Out of Range", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            double total = quiz + midterm + finalExam;

            if (total > 100)
            {
                MessageBox.Show("Total score cannot exceed 100. Please check the entered marks.", "Out of Range", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string grade;
            if (total >= 90)
                grade = "A";
            else if (total >= 80)
                grade = "B";
            else if (total >= 70)
                grade = "C";
            else if (total >= 60)
                grade = "D";
            else
                grade = "F";

            lblTotal.Text = $"Total ({txtName.Text}): {total}";
            lblGrade.Text = $"Grade: {grade}";
        }
    }
}