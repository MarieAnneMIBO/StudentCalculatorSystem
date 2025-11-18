using System;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Windows.Forms;

namespace StudentCalculatorSystem.Database
{
    public static class DatabaseHelper
    {
        // Path of the database file inside your project folder
        private static readonly string dbPath =
            Path.Combine(Application.StartupPath, "Database", "student_system.db");

        private static readonly string connectionString =
            $"Data Source={dbPath};Version=3;";

        // ----------------------------------------------
        // Initialize Database - Creates folder, db file,
        // and all tables safely
        // ----------------------------------------------
        public static void InitializeDatabase()
        {
            try
            {
                // Ensure folder exists
                string folder = Path.GetDirectoryName(dbPath);
                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                // Ensure DB file exists
                if (!File.Exists(dbPath))
                {
                    SQLiteConnection.CreateFile(dbPath);
                }

                using (var conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();

                    // USERS TABLE
                    string usersTable = @"
                        CREATE TABLE IF NOT EXISTS Users (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            Username TEXT NOT NULL UNIQUE,
                            Password TEXT NOT NULL
                        );";

                    // STUDENTS TABLE
                    string studentsTable = @"
                        CREATE TABLE IF NOT EXISTS Students (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            Name TEXT NOT NULL
                        );";

                    // GRADES TABLE
                    string gradesTable = @"
                        CREATE TABLE IF NOT EXISTS Grades (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            StudentId INTEGER NOT NULL,
                            Subject TEXT NOT NULL,
                            Q1 REAL,
                            Q2 REAL,
                            Q3 REAL,
                            Q4 REAL,
                            FOREIGN KEY(StudentId) REFERENCES Students(Id)
                        );";

                    // Execute all table creation statements
                    using (var cmd = new SQLiteCommand(usersTable, conn)) { cmd.ExecuteNonQuery(); }
                    using (var cmd = new SQLiteCommand(studentsTable, conn)) { cmd.ExecuteNonQuery(); }
                    using (var cmd = new SQLiteCommand(gradesTable, conn)) { cmd.ExecuteNonQuery(); }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Initialization Error:\n\n" + ex.Message);
            }
        }

        // ----------------------------------------------
        // Register new user
        // ----------------------------------------------
        public static bool Register(string username, string password)
        {
            try
            {
                using (var conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();

                    string query = "INSERT INTO Users (Username, Password) VALUES (@u, @p)";
                    using (var cmd = new SQLiteCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@u", username);
                        cmd.Parameters.AddWithValue("@p", password);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch
            {
                return false;
            }
        }

        // ----------------------------------------------
        // Login
        // ----------------------------------------------
        public static bool Login(string username, string password)
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();

                string query = "SELECT COUNT(*) FROM Users WHERE Username=@u AND Password=@p";
                using (var cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@u", username);
                    cmd.Parameters.AddWithValue("@p", password);

                    int count = Convert.ToInt32(cmd.ExecuteScalar());
                    return count > 0;
                }
            }
        }

        // ----------------------------------------------
        // Add a Student
        // ----------------------------------------------
        public static bool AddStudent(string name)
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();

                string sql = "INSERT INTO Students (Name) VALUES (@name);";

                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@name", name);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        // ----------------------------------------------
        // Load all students
        // ----------------------------------------------
        public static DataTable GetStudents()
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();

                string sql = "SELECT Id, Name FROM Students ORDER BY Name;";

                using (var da = new SQLiteDataAdapter(sql, conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }
    }
}
