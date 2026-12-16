using System;
using System.Drawing;
using System.Windows.Forms;

namespace CourseRegistrationSystem
{
    public partial class Form1 : Form
    {
        private TextBox txtStudentName;
        private TextBox txtStudentID;
        private ComboBox cmbLevel;
        private GroupBox grpStudyType;
        private RadioButton rdoFullTime;
        private RadioButton rdoPartTime;
        private GroupBox grpSkills;
        private CheckBox chkCSharp;
        private CheckBox chkPython;
        private CheckBox chkSQL;
        private ListBox lstCourses;
        private Button btnRegister;
        private Button btnClear;
        private Label lblResult;

        public Form1()
        {
            InitializeComponent();
            SetupUI();
        }

        private void SetupUI()
        {
            this.Text = "Course Registration System - Assignment 5";
            this.Size = new Size(560, 480);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 9.5F);

            // Sol Taraf: Öğrenci Bilgileri
            Label lblName = new Label { Text = "Student Name:", Location = new Point(20, 25), AutoSize = true };
            txtStudentName = new TextBox { Name = "txtStudentName", Location = new Point(130, 22), Width = 160 };

            Label lblID = new Label { Text = "Student ID:", Location = new Point(20, 60), AutoSize = true };
            txtStudentID = new TextBox { Name = "txtStudentID", Location = new Point(130, 57), Width = 160 };

            Label lblLevel = new Label { Text = "Academic Level:", Location = new Point(20, 95), AutoSize = true };
            cmbLevel = new ComboBox
            {
                Name = "cmbLevel",
                Location = new Point(130, 92),
                Width = 160,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbLevel.Items.AddRange(new string[] { "First Year", "Second Year", "Third Year", "Fourth Year" });

            // Çalışma Türü (GroupBox + RadioButtons)
            grpStudyType = new GroupBox { Name = "grpStudyType", Text = "Study Type", Location = new Point(20, 130), Size = new Size(270, 65) };
            rdoFullTime = new RadioButton { Name = "rdoFullTime", Text = "Full-Time", Location = new Point(20, 28), AutoSize = true };
            rdoPartTime = new RadioButton { Name = "rdoPartTime", Text = "Part-Time", Location = new Point(140, 28), AutoSize = true };
            grpStudyType.Controls.AddRange(new Control[] { rdoFullTime, rdoPartTime });

            // Yetenekler (GroupBox + CheckBoxes)
            grpSkills = new GroupBox { Name = "grpSkills", Text = "Programming Skills", Location = new Point(20, 205), Size = new Size(270, 65) };
            chkCSharp = new CheckBox { Name = "chkCSharp", Text = "C#", Location = new Point(15, 28), AutoSize = true };
            chkPython = new CheckBox { Name = "chkPython", Text = "Python", Location = new Point(90, 28), AutoSize = true };
            chkSQL = new CheckBox { Name = "chkSQL", Text = "SQL", Location = new Point(185, 28), AutoSize = true };
            grpSkills.Controls.AddRange(new Control[] { chkCSharp, chkPython, chkSQL });

            // Sağ Taraf: Ders Seçimi (Multi-Select ListBox - Bonus Extension)
            Label lblCourses = new Label { Text = "Available Courses (Multi-Select):", Location = new Point(315, 25), AutoSize = true };
            lstCourses = new ListBox
            {
                Name = "lstCourses",
                Location = new Point(315, 50),
                Size = new Size(205, 165),
                SelectionMode = SelectionMode.MultiSimple
            };
            lstCourses.Items.AddRange(new string[]
            {
                "Visual Programming",
                "Data Structures",
                "Database Systems",
                "Computer Networks",
                "Operating Systems",
                "Software Engineering"
            });

            // Butonlar
            btnRegister = new Button
            {
                Name = "btnRegister",
                Text = "Register",
                Location = new Point(315, 230),
                Size = new Size(98, 38),
                BackColor = Color.FromArgb(128, 0, 32),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnRegister.Click += btnRegister_Click;

            btnClear = new Button
            {
                Name = "btnClear",
                Text = "Clear",
                Location = new Point(422, 230),
                Size = new Size(98, 38)
            };
            btnClear.Click += btnClear_Click;

            // Özet Çıktı Alanı
            lblResult = new Label
            {
                Name = "lblResult",
                Text = "Status: Ready for registration.",
                Location = new Point(20, 285),
                Size = new Size(500, 140),
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(8),
                BackColor = Color.WhiteSmoke
            };

            this.Controls.AddRange(new Control[]
            {
                lblName, txtStudentName, lblID, txtStudentID, lblLevel, cmbLevel,
                grpStudyType, grpSkills, lblCourses, lstCourses, btnRegister, btnClear, lblResult
            });
        }

        private bool ValidateRegistration()
        {
            if (string.IsNullOrWhiteSpace(txtStudentName.Text))
            {
                MessageBox.Show("Please enter the student name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtStudentName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtStudentID.Text))
            {
                MessageBox.Show("Please enter the student ID.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtStudentID.Focus();
                return false;
            }

            if (cmbLevel.SelectedIndex == -1)
            {
                MessageBox.Show("Please select an academic level.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbLevel.Focus();
                return false;
            }

            if (!rdoFullTime.Checked && !rdoPartTime.Checked)
            {
                MessageBox.Show("Please select a study type (Full-Time or Part-Time).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (lstCourses.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select at least one course from the list.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                lstCourses.Focus();
                return false;
            }

            return true;
        }

        private string GetSelectedSkills()
        {
            string skills = "";
            if (chkCSharp.Checked) skills += "C#, ";
            if (chkPython.Checked) skills += "Python, ";
            if (chkSQL.Checked) skills += "SQL, ";

            return skills.Length > 0 ? skills.TrimEnd(',', ' ') : "None";
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (!ValidateRegistration()) return;

            string studyType = rdoFullTime.Checked ? "Full-Time" : "Part-Time";
            string skills = GetSelectedSkills();

            int courseCount = lstCourses.SelectedItems.Count;
            int totalFee = courseCount * 100;

            string selectedCoursesText = "";
            foreach (var item in lstCourses.SelectedItems)
            {
                selectedCoursesText += item.ToString() + ", ";
            }
            selectedCoursesText = selectedCoursesText.TrimEnd(',', ' ');

            lblResult.Text = $"Registration Completed Successfully!\n" +
                             $"Student: {txtStudentName.Text} (ID: {txtStudentID.Text}) | Level: {cmbLevel.SelectedItem} ({studyType})\n" +
                             $"Skills: {skills}\n" +
                             $"Selected Courses ({courseCount}): {selectedCoursesText}\n" +
                             $"Total Fee: {totalFee} TL";
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtStudentName.Clear();
            txtStudentID.Clear();
            cmbLevel.SelectedIndex = -1;
            rdoFullTime.Checked = false;
            rdoPartTime.Checked = false;
            chkCSharp.Checked = false;
            chkPython.Checked = false;
            chkSQL.Checked = false;
            lstCourses.ClearSelected();
            lblResult.Text = "Status: Form cleared. Ready.";
            txtStudentName.Focus();
        }
    }
}