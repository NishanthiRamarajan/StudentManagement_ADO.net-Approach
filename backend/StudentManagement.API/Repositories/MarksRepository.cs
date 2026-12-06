using Microsoft.Data.SqlClient;
using StudentManagement.API.Data;
using StudentManagement.API.DTOs;
using StudentManagement.API.Interfaces;
using StudentManagement.API.Models;

namespace StudentManagement.API.Repositories
{
    public class MarksRepository : IMarksRepository
    {
        private readonly SqlConnectionFactory _factory;

        public MarksRepository(SqlConnectionFactory factory)
        {
            _factory = factory;
        }

        public async Task<int> EnterMarksAsync(EnterMarksDto marks)
        {
            using var connection = _factory.CreateConnection();
            await connection.OpenAsync();

            string query = @"
                INSERT INTO Marks (StudentId, ExaminationId, MarksObtained)
                OUTPUT INSERTED.MarkId
                SELECT @StudentId, @ExaminationId, @MarksObtained
                WHERE @MarksObtained <=
                    (SELECT TotalMarks FROM Examinations
                     WHERE ExaminationId = @ExaminationId)";

            using var command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@StudentId", marks.StudentId);
            command.Parameters.AddWithValue("@ExaminationId", marks.ExaminationId);
            command.Parameters.AddWithValue("@MarksObtained", marks.MarksObtained);

            var result = await command.ExecuteScalarAsync();

            if (result == null)
                throw new ArgumentException("Marks cannot exceed total examination marks, or examination does not exist.");

            return Convert.ToInt32(result);
        }

        public async Task<List<Mark>> GetAllAsync()
        {
            var list = new List<Mark>();

            using var connection = _factory.CreateConnection();
            await connection.OpenAsync();

            string query = @"
                SELECT M.MarkId, M.StudentId, M.ExaminationId,
                       M.MarksObtained, E.TotalMarks
                FROM Marks M
                INNER JOIN Examinations E
                    ON M.ExaminationId = E.ExaminationId
                ORDER BY M.MarkId";

            using var command = new SqlCommand(query, connection);
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
                list.Add(Map(reader));

            return list;
        }

        public async Task<List<Mark>> GetByStudentIdAsync(int studentId)
        {
            var list = new List<Mark>();

            using var connection = _factory.CreateConnection();
            await connection.OpenAsync();

            string query = @"
                SELECT M.MarkId, M.StudentId, M.ExaminationId,
                       M.MarksObtained, E.TotalMarks
                FROM Marks M
                INNER JOIN Examinations E
                    ON M.ExaminationId = E.ExaminationId
                WHERE M.StudentId = @StudentId";

            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@StudentId", studentId);

            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
                list.Add(Map(reader));

            return list;
        }

        public async Task<bool> UpdateAsync(int id, EnterMarksDto marks)
        {
            using var connection = _factory.CreateConnection();
            await connection.OpenAsync();

            string query = @"
                UPDATE Marks
                SET StudentId = @StudentId,
                    ExaminationId = @ExaminationId,
                    MarksObtained = @MarksObtained
                WHERE MarkId = @Id
                AND @MarksObtained <=
                    (SELECT TotalMarks FROM Examinations
                     WHERE ExaminationId = @ExaminationId)";

            using var command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Id", id);
            command.Parameters.AddWithValue("@StudentId", marks.StudentId);
            command.Parameters.AddWithValue("@ExaminationId", marks.ExaminationId);
            command.Parameters.AddWithValue("@MarksObtained", marks.MarksObtained);

            return await command.ExecuteNonQueryAsync() > 0;
        }

        private static Mark Map(SqlDataReader reader)
        {
            decimal obtained = reader.GetDecimal(3);
            decimal total = reader.GetDecimal(4);
            decimal percentage = total > 0 ? obtained / total * 100 : 0;

            return new Mark
            {
                MarkId = reader.GetInt32(0),
                StudentId = reader.GetInt32(1),
                ExaminationId = reader.GetInt32(2),
                MarksObtained = obtained,
                TotalMarks = total,
                Percentage = Math.Round(percentage, 2),
                Grade = CalculateGrade(percentage)
            };
        }

        private static string CalculateGrade(decimal percentage)
        {
            if (percentage >= 90) return "A+";
            if (percentage >= 80) return "A";
            if (percentage >= 70) return "B";
            if (percentage >= 60) return "C";
            if (percentage >= 50) return "D";
            if (percentage >= 40) return "E";
            return "F";
        }
    }
}