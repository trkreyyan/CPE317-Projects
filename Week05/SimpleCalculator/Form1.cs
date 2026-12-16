using System;
using System.Drawing;
using System.Windows.Forms;

namespace SimpleCalculator
{
    public partial class Form1 : Form
    {
        private TextBox txtFirstNumber;
        private TextBox txtSecondNumber;
        private Label lblResult;

        public Form1()
        {
            InitializeComponent();
            SetupUI();
        }

        private void SetupUI()
        {
            this.Text = "Simple Calculator";
            this.Size = new Size(360, 270);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 10F);

            Label l1 = new Label { Text = "First Number:", Location = new Point(25, 25), AutoSize = true };
            txtFirstNumber = new TextBox { Name = "txtFirstNumber", Location = new Point(150, 22), Width = 160 };

            Label l2 = new Label { Text = "Second Number:", Location = new Point(25, 65), AutoSize = true };
            txtSecondNumber = new TextBox { Name = "txtSecondNumber", Location = new Point(150, 62), Width = 160 };

            Button btnAdd = new Button { Name = "btnAdd", Text = "+", Location = new Point(25, 115), Width = 60, Height = 35 };
            Button btnSub = new Button { Name = "btnSub", Text = "-", Location = new Point(100, 115), Width = 60, Height = 35 };
            Button btnMul = new Button { Name = "btnMul", Text = "×", Location = new Point(175, 115), Width = 60, Height = 35 };
            Button btnDiv = new Button { Name = "btnDiv", Text = "÷", Location = new Point(250, 115), Width = 60, Height = 35 };

            btnAdd.Click += (s, e) => Calculate("+");
            btnSub.Click += (s, e) => Calculate("-");
            btnMul.Click += (s, e) => Calculate("*");
            btnDiv.Click += (s, e) => Calculate("/");

            lblResult = new Label
            {
                Name = "lblResult",
                Text = "Result: -",
                Location = new Point(25, 175),
                AutoSize = true,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold)
            };

            this.Controls.AddRange(new Control[] { l1, txtFirstNumber, l2, txtSecondNumber, btnAdd, btnSub, btnMul, btnDiv, lblResult });
        }

        private void Calculate(string operation)
        {
            if (!double.TryParse(txtFirstNumber.Text, out double num1) ||
                !double.TryParse(txtSecondNumber.Text, out double num2))
            {
                MessageBox.Show("Please enter valid numbers in both fields.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            double result = 0;

            switch (operation)
            {
                case "+":
                    result = num1 + num2;
                    break;
                case "-":
                    result = num1 - num2;
                    break;
                case "*":
                    result = num1 * num2;
                    break;
                case "/":
                    if (num2 == 0)
                    {
                        MessageBox.Show("Cannot divide by zero!", "Math Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    result = num1 / num2;
                    break;
            }

            lblResult.Text = $"Result: {result}";
        }
    }
}