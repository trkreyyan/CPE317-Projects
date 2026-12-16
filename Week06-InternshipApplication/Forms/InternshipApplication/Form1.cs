using System;
using System.Drawing;
using System.Windows.Forms;

namespace InternshipApplication
{
    public partial class Form1 : Form
    {
        private GroupBox grpStudent;
        private MaskedTextBox mtxtStudentId;
        private TextBox txtName;
        private ComboBox cmbDepartment;

        private GroupBox grpApplication;
        private DateTimePicker dtpStartDate;
        private MaskedTextBox mtxtPhone;
        private ComboBox cmbSector;

        private Button btnSubmit;
        private Button btnClear;
        private Label lblStatus;

        public Form1()
        {
            InitializeComponent();
            SetupUI();
        }

        private void SetupUI()
        {
            this.Text = "Internship Application - Assignment 6";
            this.Size = new Size(460, 440);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 9.5F);

            // 1. Grup: Student Bilgileri
            grpStudent = new GroupBox
            {
                Name = "grpStudent",
                Text = "Student Information",
                Location = new Point(20, 15),
                Size = new Size(400, 135)
            };

            Label l1 = new Label { Text = "Student ID:", Location = new Point(15, 30), AutoSize = true };
            mtxtStudentId = new MaskedTextBox
            {
                Name = "mtxtStudentId",
                Mask = "00000000",
                PromptChar = '_',
                Location = new Point(125, 27),
                Width = 250,
                TabIndex = 0
            };

            Label l2 = new Label { Text = "Full Name:", Location = new Point(15, 65), AutoSize = true };
            txtName = new TextBox
            {
                Name = "txtName",
                Location = new Point(125, 62),
                Width = 250,
                TabIndex = 1
            };

            Label l3 = new Label { Text = "Department:", Location = new Point(15, 100), AutoSize = true };
            cmbDepartment = new ComboBox
            {
                Name = "cmbDepartment",
                Location = new Point(125, 97),
                Width = 250,
                DropDownStyle = ComboBoxStyle.DropDownList,
                TabIndex = 2
            };
            // 8 farklı mühendislik bölümü
            cmbDepartment.Items.AddRange(new string[]
            {
                "Computer Engineering",
                "Software Engineering",
                "Electrical & Electronics Engineering",
                "Mechanical Engineering",
                "Industrial Engineering",
                "Civil Engineering",
                "Mechatronics Engineering",
                "Biomedical Engineering"
            });

            grpStudent.Controls.AddRange(new Control[] { l1, mtxtStudentId, l2, txtName, l3, cmbDepartment });

            // 2. Grup: Application Bilgileri
            grpApplication = new GroupBox
            {
                Name = "grpApplication",
                Text = "Application Details",
                Location = new Point(20, 160),
                Size = new Size(400, 135)
            };

            Label l4 = new Label { Text = "Start Date:", Location = new Point(15, 30), AutoSize = true };
            dtpStartDate = new DateTimePicker
            {
                Name = "dtpStartDate",
                Location = new Point(125, 27),
                Width = 250,
                Format = DateTimePickerFormat.Short,
                MinDate = DateTime.Today,
                MaxDate = DateTime.Today.AddYears(1),
                Value = DateTime.Today,
                TabIndex = 3
            };

            Label l5 = new Label { Text = "Phone:", Location = new Point(15, 65), AutoSize = true };
            mtxtPhone = new MaskedTextBox
            {
                Name = "mtxtPhone",
                Mask = "0000-000-0000",
                PromptChar = '_',
                Location = new Point(125, 62),
                Width = 250,
                TabIndex = 4
            };

            Label l6 = new Label { Text = "Sector:", Location = new Point(15, 100), AutoSize = true };
            cmbSector = new ComboBox
            {
                Name = "cmbSector",
                Location = new Point(125, 97),
                Width = 250,
                DropDownStyle = ComboBoxStyle.DropDownList,
                TabIndex = 5
            };
            cmbSector.Items.AddRange(new string[]
            {
                "Software & IT",
                "Defense Industry",
                "Automotive & Manufacturing",
                "Telecommunications",
                "Finance & FinTech",
                "Energy & Automation"
            });

            grpApplication.Controls.AddRange(new Control[] { l4, dtpStartDate, l5, mtxtPhone, l6, cmbSector });

            // Butonlar
            btnSubmit = new Button
            {
                Name = "btnSubmit",
                Text = "Submit",
                Location = new Point(20, 310),
                Size = new Size(190, 36),
                BackColor = Color.FromArgb(128, 0, 32),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                TabIndex = 6
            };
            btnSubmit.Click += btnSubmit_Click;

            btnClear = new Button
            {
                Name = "btnClear",
                Text = "Clear",
                Location = new Point(230, 310),
                Size = new Size(190, 36),
                TabIndex = 7
            };
            btnClear.Click += btnClear_Click;

            // Durum Çubuğu (Status Label)
            lblStatus = new Label
            {
                Name = "lblStatus",
                Text = "Status: Ready",
                Location = new Point(20, 360),
                Size = new Size(400, 30),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(128, 0, 32)
            };

            this.Controls.AddRange(new Control[] { grpStudent, grpApplication, btnSubmit, btnClear, lblStatus });
        }

        private bool ValidateApplication()
        {
            // 1. Format Kontrolü: 8 haneli öğrenci numarası
            if (!mtxtStudentId.MaskCompleted)
            {
                MessageBox.Show("Student ID must be exactly 8 digits.", "Format Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                mtxtStudentId.Focus();
                return false;
            }

            // 2. Format & Anlam Kontrolü: Ad Soyad
            if (string.IsNullOrWhiteSpace(txtName.Text) || txtName.Text.Trim().Length < 3)
            {
                MessageBox.Show("Please enter a valid full name (at least 3 characters).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return false;
            }

            // 3. Seçim Kontrolü: Bölüm
            if (cmbDepartment.SelectedIndex == -1)
            {
                MessageBox.Show("Please select your department.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbDepartment.Focus();
                return false;
            }

            // 4. Anlam (Semantic) Kontrolü: Tarih bugünden önce veya 1 yıldan sonra olamaz
            DateTime selectedDate = dtpStartDate.Value.Date;
            if (selectedDate < DateTime.Today || selectedDate > DateTime.Today.AddYears(1))
            {
                MessageBox.Show("Start date must be between today and one year from today.", "Semantic Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpStartDate.Focus();
                return false;
            }

            // 5. Format Kontrolü: Telefon numarası eksiksiz olmalı
            if (!mtxtPhone.MaskCompleted)
            {
                MessageBox.Show("Please enter a complete 11-digit phone number (05XX-XXX-XXXX).", "Format Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                mtxtPhone.Focus();
                return false;
            }

            // 6. Seçim Kontrolü: Sektör
            if (cmbSector.SelectedIndex == -1)
            {
                MessageBox.Show("Please select an internship sector.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbSector.Focus();
                return false;
            }

            return true;
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (!ValidateApplication()) return;

            string summary = $"Application Submitted!\n\n" +
                             $"ID: {mtxtStudentId.Text}\n" +
                             $"Name: {txtName.Text.Trim()}\n" +
                             $"Department: {cmbDepartment.SelectedItem}\n" +
                             $"Start Date: {dtpStartDate.Value.ToShortDateString()}\n" +
                             $"Phone: {mtxtPhone.Text}\n" +
                             $"Sector: {cmbSector.SelectedItem}";

            MessageBox.Show(summary, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearForm();
            lblStatus.Text = "Status: Application submitted successfully!";
        }

        private void ClearForm()
        {
            mtxtStudentId.Clear();
            txtName.Clear();
            cmbDepartment.SelectedIndex = -1;
            dtpStartDate.Value = DateTime.Today;
            mtxtPhone.Clear();
            cmbSector.SelectedIndex = -1;
            lblStatus.Text = "Status: Ready";
            mtxtStudentId.Focus();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }
    }
}