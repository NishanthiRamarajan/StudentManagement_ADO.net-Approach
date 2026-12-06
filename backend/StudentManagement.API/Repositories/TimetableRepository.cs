using Microsoft.Data.SqlClient;
using StudentManagement.API.Data;
using StudentManagement.API.DTOs;
using StudentManagement.API.Interfaces;
using StudentManagement.API.Models;

namespace StudentManagement.API.Repositories
{
    public class TimetableRepository : ITimetableRepository
    {
        private readonly SqlConnectionFactory _factory;

        public TimetableRepository(SqlConnectionFactory factory)
        {
            _factory = factory;
        }

        public async Task<int> CreateAsync(CreateTimetableDto t)
        {
            using var connection = _factory.CreateConnection();
            await connection.OpenAsync();

            string query = @"
                IF EXISTS
                (
                    SELECT 1 FROM Timetable
                    WHERE DayOfWeek = @DayOfWeek
                    AND (TeacherId = @TeacherId OR StudentId = @StudentId)
                    AND @StartTime < EndTime
                    AND @EndTime > StartTime
                )
                    THROW 50001, 'Timetable conflict detected.', 1;

                INSERT INTO Timetable
                (StudentId, TeacherId, SubjectId, DayOfWeek, StartTime, EndTime)
                OUTPUT INSERTED.TimetableId
                VALUES
                (@StudentId, @TeacherId, @SubjectId,
                 @DayOfWeek, @StartTime, @EndTime);";

            using var command = new SqlCommand(query, connection);

            AddParameters(command, t);

            return Convert.ToInt32(await command.ExecuteScalarAsync());
        }

        public async Task<List<Timetable>> GetAllAsync()
        {
            var list = new List<Timetable>();

            using var connection = _factory.CreateConnection();
            await connection.OpenAsync();

            string query = "SELECT * FROM Timetable ORDER BY DayOfWeek, StartTime";

            using var command = new SqlCommand(query, connection);
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
                list.Add(Map(reader));

            return list;
        }

        public async Task<List<Timetable>> GetByStudentIdAsync(int studentId)
        {
            var list = new List<Timetable>();

            using var connection = _factory.CreateConnection();
            await connection.OpenAsync();

            string query = @"
                SELECT * FROM Timetable
                WHERE StudentId = @StudentId
                ORDER BY StartTime";

            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@StudentId", studentId);

            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
                list.Add(Map(reader));

            return list;
        }

        public async Task<List<Timetable>> GetByTeacherIdAsync(int teacherId)
        {
            var list = new List<Timetable>();

            using var connection = _factory.CreateConnection();
            await connection.OpenAsync();

            string query = @"
                SELECT * FROM Timetable
                WHERE TeacherId = @TeacherId
                ORDER BY DayOfWeek, StartTime";

            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@TeacherId", teacherId);

            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
                list.Add(Map(reader));

            return list;
        }

        public async Task<bool> UpdateAsync(int id, CreateTimetableDto t)
        {
            using var connection = _factory.CreateConnection();
            await connection.OpenAsync();

            string query = @"
                IF EXISTS
                (
                    SELECT 1 FROM Timetable
                    WHERE TimetableId <> @Id
                    AND DayOfWeek = @DayOfWeek
                    AND (TeacherId = @TeacherId OR StudentId = @StudentId)
                    AND @StartTime < EndTime
                    AND @EndTime > StartTime
                )
                    THROW 50001, 'Timetable conflict detected.', 1;

                UPDATE Timetable
                SET StudentId = @StudentId,
                    TeacherId = @TeacherId,
                    SubjectId = @SubjectId,
                    DayOfWeek = @DayOfWeek,
                    StartTime = @StartTime,
                    EndTime = @EndTime
                WHERE TimetableId = @Id;";

            using var command = new SqlCommand(query, connection);

            AddParameters(command, t);
            command.Parameters.AddWithValue("@Id", id);

            return await command.ExecuteNonQueryAsync() > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var connection = _factory.CreateConnection();
            await connection.OpenAsync();

            string query = "DELETE FROM Timetable WHERE TimetableId = @Id";

            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Id", id);

            return await command.ExecuteNonQueryAsync() > 0;
        }

        private static void AddParameters(
            SqlCommand command, CreateTimetableDto t)
        {
            command.Parameters.AddWithValue("@StudentId", t.StudentId);
            command.Parameters.AddWithValue("@TeacherId", t.TeacherId);
            command.Parameters.AddWithValue("@SubjectId", t.SubjectId);
            command.Parameters.AddWithValue("@DayOfWeek", t.DayOfWeek);
            command.Parameters.AddWithValue("@StartTime", t.StartTime);
            command.Parameters.AddWithValue("@EndTime", t.EndTime);
        }

        private static Timetable Map(SqlDataReader reader)
        {
            return new Timetable
            {
                TimetableId = reader.GetInt32(0),
                StudentId = reader.GetInt32(1),
                TeacherId = reader.GetInt32(2),
                SubjectId = reader.GetInt32(3),
                DayOfWeek = reader.GetString(4),
                StartTime = reader.GetTimeSpan(5),
                EndTime = reader.GetTimeSpan(6)
            };
        }
    }
}