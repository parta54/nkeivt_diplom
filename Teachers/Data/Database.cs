using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Teachers.Models;

namespace Teachers.Data
{
    public class Database
    {
        private string connectionString = "Data Source=database.db";
        public Database() 
        {
            Initialize();
        }
        public void Initialize()
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = @"CREATE TABLE IF NOT EXISTS Teachers ( Id INTEGER PRIMARY KEY AUTOINCREMENT, Name TEXT NOT NULL);";
                command.ExecuteNonQuery();
                command.CommandText = @"CREATE TABLE IF NOT EXISTS Subjects ( Id INTEGER PRIMARY KEY AUTOINCREMENT, Name TEXT NOT NULL);";
                command.ExecuteNonQuery();
                command.CommandText = @"CREATE TABLE IF NOT EXISTS Lessons (Id INTEGER PRIMARY KEY AUTOINCREMENT, TeacherId INTEGER, SubjectId INTEGER, DateTime TEXT, FOREIGN KEY (TeacherId) REFERENCES Teachers(Id), FOREIGN KEY (SubjectId) REFERENCES Subjects(Id));";
                command.ExecuteNonQuery();
                command.CommandText = @"CREATE TABLE IF NOT EXISTS Attendance ( Id INTEGER PRIMARY KEY AUTOINCREMENT, LessonId INTEGER, Status TEXT, FOREIGN KEY (LessonId) REFERENCES Lessons(Id));";
                command.ExecuteNonQuery();
                command.CommandText = @"CREATE TABLE IF NOT EXISTS Users ( Id INTEGER PRIMARY KEY AUTOINCREMENT, Login TEXT NOT NULL, Password TEXT NOT NULL);";
                command.ExecuteNonQuery();
            }
        }

        public void AddTeacher(string name)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "INSERT INTO Teachers (Name) VALUES (@name)";
                command.Parameters.AddWithValue("@name", name);
                command.ExecuteNonQuery();
            }
        }
        public void AddSubject(string name)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "INSERT INTO Subjects (Name) VALUES (@name)";
                command.Parameters.AddWithValue("@name", name);
                command.ExecuteNonQuery();
            }
        }
        public void AddLesson(Lesson lesson)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = @"INSERT INTO Lessons (TeacherId, SubjectId, DateTime) VALUES (@teacherId, @subjectId, @dateTime)";
                command.Parameters.AddWithValue("@teacherId", lesson.TeacherId);
                command.Parameters.AddWithValue("@subjectId", lesson.SubjectId);
                command.Parameters.AddWithValue("@dateTime", lesson.DateTime.ToString("yyyy-MM-dd HH:mm:ss"));
                command.ExecuteNonQuery();
            }
        }
        public void AddAttendance(Attendance attendance)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = @"INSERT INTO Attendance (LessonId, Status) VALUES (@lessonId, @status)";
                command.Parameters.AddWithValue("@lessonId", attendance.LessonId);
                command.Parameters.AddWithValue("@status", attendance.Status);
                command.ExecuteNonQuery();
            }
        }
        public void AddUser(string login, string password)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "INSERT INTO Users (Login, Password) VALUES (@login, @password)";
                command.Parameters.AddWithValue("@login", login);
                command.Parameters.AddWithValue("@password", password);
                command.ExecuteNonQuery();
            }
        }
        public bool CheckUser(string login, string password)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "SELECT COUNT(*) FROM Users WHERE Login=@login AND Password=@password";
                command.Parameters.AddWithValue("@login", login);
                command.Parameters.AddWithValue("@password", password);
                return Convert.ToInt32(command.ExecuteScalar()) > 0;
            }
        }
        public List<Teacher> GetTeachers()
        {
            var list = new List<Teacher>();
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "SELECT Id, Name FROM Teachers";
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Teacher
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1)
                        });
                    }
                }
            }
            return list;
        }

        public List<Subject> GetSubjects()
        {
            var list = new List<Subject>();

            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "SELECT Id, Name FROM Subjects";
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Subject
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1)
                        });
                    }
                }
            }
            return list;
        }
        public List<dynamic> GetLessons()
        {
            var list = new List<dynamic>();

            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = @"SELECT Lessons.Id,Teachers.Name,Subjects.Name,Lessons.DateTime FROM Lessons JOIN Teachers ON Lessons.TeacherId = Teachers.Id JOIN Subjects ON Lessons.SubjectId = Subjects.Id ORDER BY Lessons.DateTime DESC";
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        DateTime dateTime = DateTime.Parse(reader.GetString(3));

                        list.Add(new
                        {
                            Id = reader.GetInt32(0),
                            TeacherName = reader.GetString(1),
                            SubjectName = reader.GetString(2),
                            Date = dateTime.ToString("yyyy-MM-dd"),
                            Time = dateTime.ToString("HH:mm"),
                            Display = $"{reader.GetString(2)} | {reader.GetString(1)} | {dateTime:yyyy-MM-dd HH:mm}"
                        });
                    }
                }
            }
            return list;
        }

        public List<dynamic> GetAttendance()
        {
            var list = new List<dynamic>();

            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = @" SELECT Attendance.Id,Teachers.Name,Subjects.Name,Lessons.DateTime,Attendance.Status FROM Attendance JOIN Lessons ON Attendance.LessonId = Lessons.Id JOIN Teachers ON Lessons.TeacherId = Teachers.Id JOIN Subjects ON Lessons.SubjectId = Subjects.Id";
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        DateTime dateTime = DateTime.Parse(reader.GetString(3));

                        list.Add(new
                        {
                            Id = reader.GetInt32(0),
                            Teacher = reader.GetString(1),
                            Subject = reader.GetString(2),
                            Date = dateTime.ToString("yyyy-MM-dd"),
                            Time = dateTime.ToString("HH:mm"),
                            Status = reader.GetString(4)
                        });
                    }
                }
            }
            return list;
        }
        public List<dynamic> GetAttendanceStats()
        {
            var list = new List<dynamic>();
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = @"SELECT Teachers.Name,COUNT(Attendance.Id) as TotalLessons, SUM(CASE WHEN Attendance.Status = 'Не был' THEN 1 ELSE 0 END) as Missed, SUM(CASE WHEN Attendance.Status = 'Был' THEN 1 ELSE 0 END) as Present, SUM(CASE WHEN Attendance.Status = 'Опоздал' THEN 1 ELSE 0 END) as Late FROM Attendance JOIN Lessons ON Attendance.LessonId = Lessons.Id JOIN Teachers ON Lessons.TeacherId = Teachers.Id GROUP BY Teachers.Name";
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new
                        {
                            Teacher = reader.GetString(0),
                            Total = reader.GetInt32(1),
                            Missed = reader.GetInt32(2),
                            Present = reader.GetInt32(3),
                            Late = reader.GetInt32(4)
                        });
                    }
                }
            }
            return list;
        }
        public bool DeleteTeacher(int id)
        {
            try
            {
                using (var connection = new SqliteConnection(connectionString))
                {
                    connection.Open();
                    var command = connection.CreateCommand();
                    command.CommandText = "DELETE FROM Teachers WHERE Id=@id";
                    command.Parameters.AddWithValue("@id", id);
                    command.ExecuteNonQuery();
                }
                return true;
            }
            catch
            {
                return false;
            }
        }
        public bool DeleteSubject(int id)
        {
            try
            {
                using (var connection = new SqliteConnection(connectionString))
                {
                    connection.Open();
                    var command = connection.CreateCommand();
                    command.CommandText = "DELETE FROM Subjects WHERE Id=@id";
                    command.Parameters.AddWithValue("@id", id);
                    command.ExecuteNonQuery();
                }
                return true;
            }
            catch
            {
                return false;
            }
        }
        public void UpdateTeacher(int id, string name)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "UPDATE Teachers SET Name = @name WHERE Id = @id";
                command.Parameters.AddWithValue("@name", name);
                command.Parameters.AddWithValue("@id", id);
                command.ExecuteNonQuery();
            }
        }
        public void UpdateSubject(int id, string name)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "UPDATE Subjects SET Name = @name WHERE Id = @id";
                command.Parameters.AddWithValue("@name", name);
                command.Parameters.AddWithValue("@id", id);
                command.ExecuteNonQuery();
            }
        }
    }
}