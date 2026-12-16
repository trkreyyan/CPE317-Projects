using System;
using System.Data;
using Microsoft.Data.Sqlite;

namespace Week11_StudentManager.Data
{
    public static class Db
    {
        private const string Cs = "Data Source=kbu_students.db";

        public static SqliteConnection GetConnection() => new SqliteConnection(Cs);

        public static void InitializeDatabase()
        {
            using var conn = GetConnection();
            conn.Open();

            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS students (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    name TEXT NOT NULL,
                    dept TEXT NOT NULL,
                    gpa REAL NOT NULL CHECK (gpa >= 0 AND gpa <= 4)
                );";
            cmd.ExecuteNonQuery();

            using var countCmd = conn.CreateCommand();
            countCmd.CommandText = "SELECT COUNT(*) FROM students;";
            long count = Convert.ToInt64(countCmd.ExecuteScalar());

            if (count == 0)
            {
                using var seedCmd = conn.CreateCommand();
                seedCmd.CommandText = @"
                    INSERT INTO students (name, dept, gpa) VALUES
                    ('Zeynep Aslan', 'CE', 3.91),
                    ('Ayse Demir', 'CE', 3.42),
                    ('Can Yilmaz', 'CE', 3.05),
                    ('Mert Kaya', 'EE', 2.71);";
                seedCmd.ExecuteNonQuery();
            }
        }

        public static DataTable LoadStudents()
        {
            using var conn = GetConnection();
            conn.Open();

            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT id, name, dept, gpa FROM students ORDER BY id ASC;";

            var table = new DataTable();
            using var reader = cmd.ExecuteReader();
            table.Load(reader);
            return table;
        }

        public static int GetStudentCount()
        {
            using var conn = GetConnection();
            conn.Open();

            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT COUNT(*) FROM students;";
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public static int CreateStudent(string name, string dept, double gpa)
        {
            using var conn = GetConnection();
            conn.Open();

            using var cmd = conn.CreateCommand();
            cmd.CommandText = "INSERT INTO students (name, dept, gpa) VALUES ($n, $d, $g);";
            cmd.Parameters.AddWithValue("$n", name);
            cmd.Parameters.AddWithValue("$d", dept);
            cmd.Parameters.AddWithValue("$g", gpa);
            return cmd.ExecuteNonQuery();
        }

        public static int UpdateStudent(int id, string name, string dept, double gpa)
        {
            using var conn = GetConnection();
            conn.Open();

            using var cmd = conn.CreateCommand();
            cmd.CommandText = "UPDATE students SET name = $n, dept = $d, gpa = $g WHERE id = $id;";
            cmd.Parameters.AddWithValue("$n", name);
            cmd.Parameters.AddWithValue("$d", dept);
            cmd.Parameters.AddWithValue("$g", gpa);
            cmd.Parameters.AddWithValue("$id", id);
            return cmd.ExecuteNonQuery();
        }

        public static int DeleteStudent(int id)
        {
            using var conn = GetConnection();
            conn.Open();

            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM students WHERE id = $id;";
            cmd.Parameters.AddWithValue("$id", id);
            return cmd.ExecuteNonQuery();
        }
    }
}