using System;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;
using Week11_StudentManager.Data;

namespace Week11_StudentManager
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                Db.InitializeDatabase();
                cmbDept.SelectedIndex = 0;
                LoadGrid();
            }
            catch (SqliteException ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadGrid()
        {
            dataGridView1.DataSource = Db.LoadStudents();
            lblCount.Text = $"Total Students: {Db.GetStudentCount()}";
        }

        private void ClearForm()
        {
            txtName.Clear();
            txtGpa.Clear();
            if (cmbDept.Items.Count > 0) cmbDept.SelectedIndex = 0;
            txtName.Focus();
        }

        private int SelectedId()
        {
            if (dataGridView1.CurrentRow == null) return -1;
            return Convert.ToInt32(dataGridView1.CurrentRow.Cells["id"].Value);
        }

        private bool ValidateInputs(out double gpa)
        {
            gpa = 0;
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Please enter the student name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return false;
            }
            if (cmbDept.SelectedItem == null)
            {
                MessageBox.Show("Please select a department.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!double.TryParse(txtGpa.Text.Trim(), out gpa) || gpa < 0 || gpa > 4)
            {
                MessageBox.Show("GPA must be a valid number between 0 and 4.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtGpa.Focus();
                return false;
            }
            return true;
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dataGridView1.CurrentRow == null) return;
            txtName.Text = dataGridView1.CurrentRow.Cells["name"].Value?.ToString() ?? "";
            cmbDept.SelectedItem = dataGridView1.CurrentRow.Cells["dept"].Value?.ToString() ?? "CE";
            txtGpa.Text = dataGridView1.CurrentRow.Cells["gpa"].Value?.ToString() ?? "";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs(out double gpa)) return;

            try
            {
                int rows = Db.CreateStudent(txtName.Text.Trim(), cmbDept.SelectedItem.ToString()!, gpa);
                if (rows == 1)
                {
                    MessageBox.Show("Student added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadGrid();
                    ClearForm();
                }
            }
            catch (SqliteException ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            int id = SelectedId();
            if (id == -1)
            {
                MessageBox.Show("Please select a student row first.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (!ValidateInputs(out double gpa)) return;

            try
            {
                int rows = Db.UpdateStudent(id, txtName.Text.Trim(), cmbDept.SelectedItem.ToString()!, gpa);
                if (rows == 1)
                {
                    MessageBox.Show("Student updated successfully.", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadGrid();
                }
                else
                {
                    MessageBox.Show("Record no longer exists. Refreshing list.", "Stale Record", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    LoadGrid();
                }
            }
            catch (SqliteException ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int id = SelectedId();
            if (id == -1)
            {
                MessageBox.Show("Please select a student row to delete.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirm = MessageBox.Show($"Delete student ID {id}?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            try
            {
                int rows = Db.DeleteStudent(id);
                if (rows == 1)
                {
                    LoadGrid();
                    ClearForm();
                }
                else
                {
                    MessageBox.Show("Record was already deleted.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadGrid();
                }
            }
            catch (SqliteException ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadGrid();
        }
    }
}