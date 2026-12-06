
using Microsoft.Data.SqlClient;
using StudentManagement.API.Data;
using StudentManagement.API.DTOs;
using StudentManagement.API.Interfaces;
using StudentManagement.API.Models;

namespace StudentManagement.API.Repositories
{
    public class StudentSubjectRepository : IStudentSubjectRepository
    {
        private readonly SqlConnectionFactory _connectionFactory;

        public StudentSubjectRepository(SqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        // Enroll a student in a subject
        public async Task<int> EnrollAsync(EnrollStudentDto enrollment)
        {
            using SqlConnection connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            string query = @"
                INSERT INTO StudentSubjects (StudentId, SubjectId)
                OUTPUT INSERTED.StudentSubjectId
                VALUES (@StudentId, @SubjectId);";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@StudentId", enrollment.StudentId);
            command.Parameters.AddWithValue("@SubjectId", enrollment.SubjectId);

            object? result = await command.ExecuteScalarAsync();

            return Convert.ToInt32(result);
        }

        // Get all student-subject enrollments
        public async Task<List<StudentSubject>> GetAllAsync()
        {
            var enrollments = new List<StudentSubject>();

            using SqlConnection connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            string query = @"
                SELECT StudentSubjectId, StudentId, SubjectId
                FROM StudentSubjects
                ORDER BY StudentSubjectId;";

            using SqlCommand command = new SqlCommand(query, connection);
            using SqlDataReader reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                enrollments.Add(new StudentSubject
                {
                    StudentSubjectId = reader.GetInt32(0),
                    StudentId = reader.GetInt32(1),
                    SubjectId = reader.GetInt32(2)
                });
            }

            return enrollments;
        }

        // Get subjects enrolled by a particular student
        public async Task<List<StudentSubject>> GetByStudentIdAsync(int studentId)
        {
            var enrollments = new List<StudentSubject>();

            using SqlConnection connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            string query = @"
                SELECT StudentSubjectId, StudentId, SubjectId
                FROM StudentSubjects
                WHERE StudentId = @StudentId
                ORDER BY StudentSubjectId;";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@StudentId", studentId);

            using SqlDataReader reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                enrollments.Add(new StudentSubject
                {
                    StudentSubjectId = reader.GetInt32(0),
                    StudentId = reader.GetInt32(1),
                    SubjectId = reader.GetInt32(2)
                });
            }

            return enrollments;
        }

        // Remove a student enrollment
        public async Task<bool> RemoveEnrollmentAsync(int studentSubjectId)
        {
            using SqlConnection connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            string query = @"
                DELETE FROM StudentSubjects
                WHERE StudentSubjectId = @StudentSubjectId;";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@StudentSubjectId", studentSubjectId);

            int rowsAffected = await command.ExecuteNonQueryAsync();

            return rowsAffected > 0;
        }
    }
}
