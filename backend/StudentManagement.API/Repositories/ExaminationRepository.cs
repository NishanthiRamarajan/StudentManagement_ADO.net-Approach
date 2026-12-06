using Microsoft.Data.SqlClient;
using StudentManagement.API.Data;
using StudentManagement.API.DTOs;
using StudentManagement.API.Interfaces;
using StudentManagement.API.Models;

namespace StudentManagement.API.Repositories
{
    public class ExaminationRepository : IExaminationRepository
    {
        private readonly SqlConnectionFactory _factory;

        public ExaminationRepository(SqlConnectionFactory factory)
        {
            _factory = factory;
        }

        public async Task<int> CreateAsync(CreateExaminationDto exam)
        {
            using var connection = _factory.CreateConnection();
            await connection.OpenAsync();

            string query = @"
                INSERT INTO Examinations
                (SubjectId, ExamName, ExamDate, TotalMarks)
                OUTPUT INSERTED.ExaminationId
                VALUES
                (@SubjectId, @ExamName, @ExamDate, @TotalMarks)";

            using var command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@SubjectId", exam.SubjectId);
            command.Parameters.AddWithValue("@ExamName", exam.ExamName);
            command.Parameters.AddWithValue("@ExamDate", exam.ExamDate.Date);
            command.Parameters.AddWithValue("@TotalMarks", exam.TotalMarks);

            return Convert.ToInt32(await command.ExecuteScalarAsync());
        }

        public async Task<List<Examination>> GetAllAsync()
        {
            var list = new List<Examination>();

            using var connection = _factory.CreateConnection();
            await connection.OpenAsync();

            string query = @"
                SELECT ExaminationId, SubjectId, ExamName, ExamDate, TotalMarks
                FROM Examinations
                ORDER BY ExamDate DESC";

            using var command = new SqlCommand(query, connection);
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
                list.Add(Map(reader));

            return list;
        }

        public async Task<Examination?> GetByIdAsync(int id)
        {
            using var connection = _factory.CreateConnection();
            await connection.OpenAsync();

            string query = @"
                SELECT ExaminationId, SubjectId, ExamName, ExamDate, TotalMarks
                FROM Examinations
                WHERE ExaminationId = @Id";

            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Id", id);

            using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
                return Map(reader);

            return null;
        }

        public async Task<bool> UpdateAsync(int id, UpdateExaminationDto exam)
        {
            using var connection = _factory.CreateConnection();
            await connection.OpenAsync();

            string query = @"
                UPDATE Examinations
                SET SubjectId = @SubjectId,
                    ExamName = @ExamName,
                    ExamDate = @ExamDate,
                    TotalMarks = @TotalMarks
                WHERE ExaminationId = @Id";

            using var command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Id", id);
            command.Parameters.AddWithValue("@SubjectId", exam.SubjectId);
            command.Parameters.AddWithValue("@ExamName", exam.ExamName);
            command.Parameters.AddWithValue("@ExamDate", exam.ExamDate.Date);
            command.Parameters.AddWithValue("@TotalMarks", exam.TotalMarks);

            return await command.ExecuteNonQueryAsync() > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var connection = _factory.CreateConnection();
            await connection.OpenAsync();

            string query = "DELETE FROM Examinations WHERE ExaminationId = @Id";

            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Id", id);

            return await command.ExecuteNonQueryAsync() > 0;
        }

        private static Examination Map(SqlDataReader reader)
        {
            return new Examination
            {
                ExaminationId = reader.GetInt32(0),
                SubjectId = reader.GetInt32(1),
                ExamName = reader.GetString(2),
                ExamDate = reader.GetDateTime(3),
                TotalMarks = reader.GetDecimal(4)
            };
        }
    }
}