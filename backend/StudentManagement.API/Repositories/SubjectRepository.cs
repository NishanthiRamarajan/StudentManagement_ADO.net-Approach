
using Microsoft.Data.SqlClient;
using StudentManagement.API.Data;
using StudentManagement.API.DTOs;
using StudentManagement.API.Interfaces;
using StudentManagement.API.Models;

namespace StudentManagement.API.Repositories
{
    public class SubjectRepository : ISubjectRepository
    {
        private readonly SqlConnectionFactory _connectionFactory;

        public SubjectRepository(SqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<int> CreateAsync(CreateSubjectDto subject)
        {
            using SqlConnection connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            string query = @"
                INSERT INTO Subjects
                    (SubjectCode, SubjectName, Department, Semester)
                OUTPUT INSERTED.SubjectId
                VALUES
                    (@SubjectCode, @SubjectName, @Department, @Semester);";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@SubjectCode", subject.SubjectCode);
            command.Parameters.AddWithValue("@SubjectName", subject.SubjectName);
            command.Parameters.AddWithValue("@Department", subject.Department);
            command.Parameters.AddWithValue("@Semester", subject.Semester);

            object? result = await command.ExecuteScalarAsync();

            return Convert.ToInt32(result);
        }

        public async Task<List<Subject>> GetAllAsync()
        {
            var subjects = new List<Subject>();

            using SqlConnection connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            string query = @"
                SELECT SubjectId, SubjectCode, SubjectName, Department, Semester
                FROM Subjects
                ORDER BY SubjectId;";

            using SqlCommand command = new SqlCommand(query, connection);
            using SqlDataReader reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                subjects.Add(new Subject
                {
                    SubjectId = reader.GetInt32(0),
                    SubjectCode = reader.GetString(1),
                    SubjectName = reader.GetString(2),
                    Department = reader.GetString(3),
                    Semester = reader.GetInt32(4)
                });
            }

            return subjects;
        }

        public async Task<Subject?> GetByIdAsync(int id)
        {
            using SqlConnection connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            string query = @"
                SELECT SubjectId, SubjectCode, SubjectName, Department, Semester
                FROM Subjects
                WHERE SubjectId = @SubjectId;";

            using SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@SubjectId", id);

            using SqlDataReader reader = await command.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
                return null;

            return new Subject
            {
                SubjectId = reader.GetInt32(0),
                SubjectCode = reader.GetString(1),
                SubjectName = reader.GetString(2),
                Department = reader.GetString(3),
                Semester = reader.GetInt32(4)
            };
        }

        public async Task<bool> UpdateAsync(int id, CreateSubjectDto subject)
        {
            using SqlConnection connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            string query = @"
                UPDATE Subjects
                SET SubjectCode = @SubjectCode,
                    SubjectName = @SubjectName,
                    Department = @Department,
                    Semester = @Semester
                WHERE SubjectId = @SubjectId;";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@SubjectId", id);
            command.Parameters.AddWithValue("@SubjectCode", subject.SubjectCode);
            command.Parameters.AddWithValue("@SubjectName", subject.SubjectName);
            command.Parameters.AddWithValue("@Department", subject.Department);
            command.Parameters.AddWithValue("@Semester", subject.Semester);

            int rowsAffected = await command.ExecuteNonQueryAsync();

            return rowsAffected > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using SqlConnection connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            string query = @"
                DELETE FROM Subjects
                WHERE SubjectId = @SubjectId;";

            using SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@SubjectId", id);

            int rowsAffected = await command.ExecuteNonQueryAsync();

            return rowsAffected > 0;
        }
    }
}
