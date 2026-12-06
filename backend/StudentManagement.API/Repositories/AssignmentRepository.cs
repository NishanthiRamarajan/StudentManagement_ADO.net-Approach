
using Microsoft.Data.SqlClient;
using StudentManagement.API.Data;
using StudentManagement.API.DTOs;
using StudentManagement.API.Interfaces;
using StudentManagement.API.Models;

namespace StudentManagement.API.Repositories
{
    public class AssignmentRepository : IAssignmentRepository
    {
        private readonly SqlConnectionFactory _connectionFactory;

        public AssignmentRepository(SqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<int> CreateAsync(CreateAssignmentDto assignment)
        {
            using SqlConnection connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            string query = @"
                INSERT INTO StudentTeacherAssignments
                    (StudentId, TeacherId)
                OUTPUT INSERTED.AssignmentId
                VALUES
                    (@StudentId, @TeacherId);";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@StudentId", assignment.StudentId);
            command.Parameters.AddWithValue("@TeacherId", assignment.TeacherId);

            return (int)await command.ExecuteScalarAsync();
        }

        public async Task<List<StudentTeacherAssignment>> GetAllAsync()
        {
            var assignments = new List<StudentTeacherAssignment>();

            using SqlConnection connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            string query = @"
                SELECT AssignmentId, StudentId, TeacherId, AssignedDate
                FROM StudentTeacherAssignments
                ORDER BY AssignmentId;";

            using SqlCommand command = new SqlCommand(query, connection);
            using SqlDataReader reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                assignments.Add(new StudentTeacherAssignment
                {
                    AssignmentId = reader.GetInt32(0),
                    StudentId = reader.GetInt32(1),
                    TeacherId = reader.GetInt32(2),
                    AssignedDate = reader.GetDateTime(3)
                });
            }

            return assignments;
        }

        public async Task<StudentTeacherAssignment?> GetByIdAsync(int id)
        {
            using SqlConnection connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            string query = @"
                SELECT AssignmentId, StudentId, TeacherId, AssignedDate
                FROM StudentTeacherAssignments
                WHERE AssignmentId = @AssignmentId;";

            using SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@AssignmentId", id);

            using SqlDataReader reader = await command.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
                return null;

            return new StudentTeacherAssignment
            {
                AssignmentId = reader.GetInt32(0),
                StudentId = reader.GetInt32(1),
                TeacherId = reader.GetInt32(2),
                AssignedDate = reader.GetDateTime(3)
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using SqlConnection connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            string query = @"
                DELETE FROM StudentTeacherAssignments
                WHERE AssignmentId = @AssignmentId;";

            using SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@AssignmentId", id);

            int rowsAffected = await command.ExecuteNonQueryAsync();

            return rowsAffected > 0;
        }
    }
}
