
using Microsoft.Data.SqlClient;
using StudentManagement.API.Data;
using StudentManagement.API.DTOs;
using StudentManagement.API.Interfaces;
using StudentManagement.API.Models;

namespace StudentManagement.API.Repositories
{
    public class TeacherSubjectRepository : ITeacherSubjectRepository
    {
        private readonly SqlConnectionFactory _connectionFactory;

        public TeacherSubjectRepository(SqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        // Assign a subject to a teacher
        public async Task<int> AssignSubjectAsync(
            AssignSubjectToTeacherDto assignment)
        {
            using SqlConnection connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            string query = @"
                INSERT INTO TeacherSubjects (TeacherId, SubjectId)
                OUTPUT INSERTED.TeacherSubjectId
                VALUES (@TeacherId, @SubjectId);";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@TeacherId", assignment.TeacherId);
            command.Parameters.AddWithValue("@SubjectId", assignment.SubjectId);

            object? result = await command.ExecuteScalarAsync();

            return Convert.ToInt32(result);
        }

        // Get all teacher-subject assignments
        public async Task<List<TeacherSubject>> GetAllAsync()
        {
            var assignments = new List<TeacherSubject>();

            using SqlConnection connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            string query = @"
                SELECT TeacherSubjectId, TeacherId, SubjectId
                FROM TeacherSubjects
                ORDER BY TeacherSubjectId;";

            using SqlCommand command = new SqlCommand(query, connection);
            using SqlDataReader reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                assignments.Add(new TeacherSubject
                {
                    TeacherSubjectId = reader.GetInt32(0),
                    TeacherId = reader.GetInt32(1),
                    SubjectId = reader.GetInt32(2)
                });
            }

            return assignments;
        }

        // Get subjects assigned to a particular teacher
        public async Task<List<TeacherSubject>> GetByTeacherIdAsync(int teacherId)
        {
            var assignments = new List<TeacherSubject>();

            using SqlConnection connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            string query = @"
                SELECT TeacherSubjectId, TeacherId, SubjectId
                FROM TeacherSubjects
                WHERE TeacherId = @TeacherId
                ORDER BY TeacherSubjectId;";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@TeacherId", teacherId);

            using SqlDataReader reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                assignments.Add(new TeacherSubject
                {
                    TeacherSubjectId = reader.GetInt32(0),
                    TeacherId = reader.GetInt32(1),
                    SubjectId = reader.GetInt32(2)
                });
            }

            return assignments;
        }

        // Remove a teacher-subject assignment
        public async Task<bool> RemoveAssignmentAsync(int teacherSubjectId)
        {
            using SqlConnection connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            string query = @"
                DELETE FROM TeacherSubjects
                WHERE TeacherSubjectId = @TeacherSubjectId;";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@TeacherSubjectId", teacherSubjectId);

            int rowsAffected = await command.ExecuteNonQueryAsync();

            return rowsAffected > 0;
        }
    }
}
