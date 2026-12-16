using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace Week12_Labs
{
    public class DoubleBufferedPanel : Panel
    {
        public DoubleBufferedPanel()
        {
            this.DoubleBuffered = true;
        }
    }

    public partial class Form1 : Form
    {
        private const string Cs = "Data Source=UniversityDB.db";

        // Lab 3 Car position
        private int carX = 40;

        // Lab 4 Ball position & velocity
        private int ballX = 60;
        private int ballY = 50;
        private int dirX = 1;
        private int dirY = 1;
        private int ballSpeed = 5;
        private const int BallSize = 36;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                InitializeDatabase();
                LoadStudents();
                timerCar.Start();
                timerBall.Start();
            }
            catch (SqliteException ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ==================== LAB 1 & 2: DATABASE CRUD ====================
        private void InitializeDatabase()
        {
            using var con = new SqliteConnection(Cs);
            con.Open();

            using var cmd = con.CreateCommand();
            cmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS Students (
                    StudentID INTEGER PRIMARY KEY AUTOINCREMENT,
                    FullName TEXT NOT NULL,
                    Department TEXT NOT NULL,
                    GPA REAL NOT NULL CHECK (GPA >= 0 AND GPA <= 4)
                );";
            cmd.ExecuteNonQuery();

            using var countCmd = con.CreateCommand();
            countCmd.CommandText = "SELECT COUNT(*) FROM Students;";
            if (Convert.ToInt32(countCmd.ExecuteScalar()) == 0)
            {
                using var seedCmd = con.CreateCommand();
                seedCmd.CommandText = @"
                    INSERT INTO Students (FullName, Department, GPA) VALUES
                    ('Ahmed Ali', 'Computer Science', 3.50),
                    ('Sara Mohammed', 'Computer Eng.', 3.80),
                    ('Omar Hassan', 'Cybersecurity', 3.20);";
                seedCmd.ExecuteNonQuery();
            }
        }

        private void LoadStudents(string search = "")
        {
            using var con = new SqliteConnection(Cs);
            con.Open();

            using var cmd = con.CreateCommand();
            if (string.IsNullOrWhiteSpace(search))
            {
                cmd.CommandText = "SELECT StudentID, FullName, Department, GPA FROM Students ORDER BY StudentID ASC;";
            }
            else
            {
                cmd.CommandText = "SELECT StudentID, FullName, Department, GPA FROM Students WHERE FullName LIKE @Name ORDER BY StudentID ASC;";
                cmd.Parameters.AddWithValue("@Name", "%" + search.Trim() + "%");
            }

            var dt = new DataTable();
            using var reader = cmd.ExecuteReader();
            dt.Load(reader);
            dgvStudents.DataSource = dt;

            using var countCmd = con.CreateCommand();
            countCmd.CommandText = "SELECT COUNT(*) FROM Students;";
            lblTotal.Text = $"Total Students: {Convert.ToInt32(countCmd.ExecuteScalar())}";
        }

        private bool ValidateInput(out decimal gpa)
        {
            gpa = 0;
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtDept.Text))
            {
                MessageBox.Show("Department is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDept.Focus();
                return false;
            }
            if (!decimal.TryParse(txtGpa.Text.Trim(), out gpa) || gpa < 0 || gpa > 4)
            {
                MessageBox.Show("GPA must be between 0.00 and 4.00.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtGpa.Focus();
                return false;
            }
            return true;
        }

        private int GetSelectedStudentId()
        {
            if (dgvStudents.CurrentRow == null) return -1;
            return Convert.ToInt32(dgvStudents.CurrentRow.Cells["StudentID"].Value);
        }

        private void ClearFields()
        {
            txtName.Clear();
            txtDept.Clear();
            txtGpa.Clear();
            txtName.Focus();
        }

        private void dgvStudents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvStudents.CurrentRow == null) return;
            txtName.Text = dgvStudents.CurrentRow.Cells["FullName"].Value?.ToString() ?? "";
            txtDept.Text = dgvStudents.CurrentRow.Cells["Department"].Value?.ToString() ?? "";
            txtGpa.Text = dgvStudents.CurrentRow.Cells["GPA"].Value?.ToString() ?? "";
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadStudents(txtSearch.Text);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput(out decimal gpa)) return;

            try
            {
                using var con = new SqliteConnection(Cs);
                con.Open();
                using var cmd = con.CreateCommand();
                cmd.CommandText = "INSERT INTO Students (FullName, Department, GPA) VALUES (@Name, @Department, @GPA);";
                cmd.Parameters.AddWithValue("@Name", txtName.Text.Trim());
                cmd.Parameters.AddWithValue("@Department", txtDept.Text.Trim());
                cmd.Parameters.AddWithValue("@GPA", gpa);
                cmd.ExecuteNonQuery();

                LoadStudents(txtSearch.Text);
                ClearFields();
            }
            catch (SqliteException ex)
            {
                MessageBox.Show(ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            int id = GetSelectedStudentId();
            if (id == -1)
            {
                MessageBox.Show("Select a student row first.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (!ValidateInput(out decimal gpa)) return;

            try
            {
                using var con = new SqliteConnection(Cs);
                con.Open();
                using var cmd = con.CreateCommand();
                cmd.CommandText = "UPDATE Students SET FullName = @Name, Department = @Department, GPA = @GPA WHERE StudentID = @ID;";
                cmd.Parameters.AddWithValue("@Name", txtName.Text.Trim());
                cmd.Parameters.AddWithValue("@Department", txtDept.Text.Trim());
                cmd.Parameters.AddWithValue("@GPA", gpa);
                cmd.Parameters.AddWithValue("@ID", id);

                int rows = cmd.ExecuteNonQuery();
                if (rows == 0)
                    MessageBox.Show("Student no longer exists.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                LoadStudents(txtSearch.Text);
            }
            catch (SqliteException ex)
            {
                MessageBox.Show(ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int id = GetSelectedStudentId();
            if (id == -1)
            {
                MessageBox.Show("Select a student row first.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show($"Delete student ID {id}?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                using var con = new SqliteConnection(Cs);
                con.Open();
                using var cmd = con.CreateCommand();
                cmd.CommandText = "DELETE FROM Students WHERE StudentID = @ID;";
                cmd.Parameters.AddWithValue("@ID", id);
                cmd.ExecuteNonQuery();

                LoadStudents(txtSearch.Text);
                ClearFields();
            }
            catch (SqliteException ex)
            {
                MessageBox.Show(ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
            txtSearch.Clear();
        }

        // ==================== LAB 3: SCENE & MOVING CAR ====================
        private void timerCar_Tick(object sender, EventArgs e)
        {
            carX += 4;
            if (carX > pnlScene.Width) carX = -110;
            pnlScene.Invalidate();
        }

        private void pnlScene_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            int w = pnlScene.Width;
            int h = pnlScene.Height;

            // Grass & Road
            g.FillRectangle(Brushes.MediumSeaGreen, 0, h - 110, w, 110);
            g.FillRectangle(Brushes.DimGray, 0, h - 75, w, 55);
            using (Pen dashPen = new Pen(Color.White, 3) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dash })
            {
                g.DrawLine(dashPen, 0, h - 48, w, h - 48);
            }

            // Sun + Rays
            g.FillEllipse(Brushes.Gold, w - 120, 25, 65, 65);
            using (Pen sunPen = new Pen(Color.Orange, 3))
            {
                g.DrawLine(sunPen, w - 88, 10, w - 88, 20);
                g.DrawLine(sunPen, w - 88, 95, w - 88, 105);
                g.DrawLine(sunPen, w - 135, 57, w - 125, 57);
                g.DrawLine(sunPen, w - 50, 57, w - 40, 57);
            }

            // House (Walls, Roof, Door, Windows)
            int houseY = h - 220;
            g.FillRectangle(Brushes.Khaki, 110, houseY, 150, 110);
            g.DrawRectangle(Pens.Black, 110, houseY, 150, 110);

            Point[] roof = { new Point(95, houseY), new Point(185, houseY - 65), new Point(275, houseY) };
            g.FillPolygon(Brushes.SaddleBrown, roof);
            g.DrawPolygon(Pens.Black, roof);

            g.FillRectangle(Brushes.Peru, 170, houseY + 55, 30, 55);
            g.FillRectangle(Brushes.LightSkyBlue, 128, houseY + 25, 30, 30);
            g.DrawRectangle(Pens.Black, 128, houseY + 25, 30, 30);
            g.FillRectangle(Brushes.LightSkyBlue, 212, houseY + 25, 30, 30);
            g.DrawRectangle(Pens.Black, 212, houseY + 25, 30, 30);

            // Tree (Trunk + Leaves)
            g.FillRectangle(Brushes.Sienna, 340, h - 165, 22, 55);
            g.FillEllipse(Brushes.ForestGreen, 315, h - 220, 72, 70);

            // Moving Car along the road
            int carY = h - 92;
            g.FillRectangle(Brushes.Crimson, carX, carY + 14, 95, 24);
            g.FillRectangle(Brushes.Firebrick, carX + 18, carY, 55, 16);
            g.FillRectangle(Brushes.LightCyan, carX + 24, carY + 3, 42, 11);
            g.FillEllipse(Brushes.Black, carX + 12, carY + 30, 20, 20);
            g.FillEllipse(Brushes.Black, carX + 62, carY + 30, 20, 20);
            g.FillEllipse(Brushes.Silver, carX + 17, carY + 35, 10, 10);
            g.FillEllipse(Brushes.Silver, carX + 67, carY + 35, 10, 10);
        }

        // ==================== LAB 4: BOUNCING BALL ====================
        private void timerBall_Tick(object sender, EventArgs e)
        {
            ballX += dirX * ballSpeed;
            ballY += dirY * ballSpeed;

            if (ballX <= 0)
            {
                ballX = 0;
                dirX = 1;
            }
            else if (ballX + BallSize >= pnlBall.ClientSize.Width)
            {
                ballX = Math.Max(0, pnlBall.ClientSize.Width - BallSize);
                dirX = -1;
            }

            if (ballY <= 0)
            {
                ballY = 0;
                dirY = 1;
            }
            else if (ballY + BallSize >= pnlBall.ClientSize.Height)
            {
                ballY = Math.Max(0, pnlBall.ClientSize.Height - BallSize);
                dirY = -1;
            }

            pnlBall.Invalidate();
        }

        private void pnlBall_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            e.Graphics.FillEllipse(Brushes.DodgerBlue, ballX, ballY, BallSize, BallSize);
            e.Graphics.DrawEllipse(Pens.Navy, ballX, ballY, BallSize, BallSize);
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            timerBall.Start();
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            timerBall.Stop();
        }

        private void trkSpeed_Scroll(object sender, EventArgs e)
        {
            ballSpeed = trkSpeed.Value;
            lblSpeed.Text = $"Speed: {ballSpeed}";
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            pnlScene.Invalidate();
            pnlBall.Invalidate();
        }
    }
}