using Microsoft.Data.SqlClient;
using StudentManagement.API.Data;
using StudentManagement.API.DTOs;
using StudentManagement.API.Interfaces;
using StudentManagement.API.Models;

namespace StudentManagement.API.Repositories
{
    public class AttendanceRepository : IAttendanceRepository
    {
        private readonly SqlConnectionFactory _connectionFactory;

        public AttendanceRepository(SqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        // Mark attendance
        public async Task<int> MarkAttendanceAsync(MarkAttendanceDto attendance)
        {
            using var connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            string query = @"
                INSERT INTO Attendance
                (StudentId, SubjectId, AttendanceDate, Status)
                OUTPUT INSERTED.AttendanceId
                VALUES
                (@StudentId, @SubjectId, @AttendanceDate, @Status)";

            using var command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@StudentId", attendance.StudentId);
            command.Parameters.AddWithValue("@SubjectId", attendance.SubjectId);
            command.Parameters.AddWithValue("@AttendanceDate", attendance.AttendanceDate.Date);
            command.Parameters.AddWithValue("@Status", attendance.Status);

            object? result = await command.ExecuteScalarAsync();

            return Convert.ToInt32(result);
        }

        // Get all attendance records
        public async Task<List<Attendance>> GetAllAsync()
        {
            var attendanceList = new List<Attendance>();

            using var connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            string query = @"
                SELECT AttendanceId, StudentId, SubjectId,
                       AttendanceDate, Status
                FROM Attendance
                ORDER BY AttendanceDate DESC";

            using var command = new SqlCommand(query, connection);
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                attendanceList.Add(MapAttendance(reader));
            }

            return attendanceList;
        }

        // Get attendance by student
        public async Task<List<Attendance>> GetByStudentIdAsync(int studentId)
        {
            var attendanceList = new List<Attendance>();

            using var connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            string query = @"
                SELECT AttendanceId, StudentId, SubjectId,
                       AttendanceDate, Status
                FROM Attendance
                WHERE StudentId = @StudentId
                ORDER BY AttendanceDate DESC";

            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@StudentId", studentId);

            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                attendanceList.Add(MapAttendance(reader));
            }

            return attendanceList;
        }

        // Get attendance by date
        public async Task<List<Attendance>> GetByDateAsync(DateTime date)
        {
            var attendanceList = new List<Attendance>();

            using var connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            string query = @"
                SELECT AttendanceId, StudentId, SubjectId,
                       AttendanceDate, Status
                FROM Attendance
                WHERE AttendanceDate = @AttendanceDate";

            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@AttendanceDate", date.Date);

            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                attendanceList.Add(MapAttendance(reader));
            }

            return attendanceList;
        }

        // Update attendance
        public async Task<bool> UpdateAsync(
            int attendanceId,
            MarkAttendanceDto attendance)
        {
            using var connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            string query = @"
                UPDATE Attendance
                SET StudentId = @StudentId,
                    SubjectId = @SubjectId,
                    AttendanceDate = @AttendanceDate,
                    Status = @Status
                WHERE AttendanceId = @AttendanceId";

            using var command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@AttendanceId", attendanceId);
            command.Parameters.AddWithValue("@StudentId", attendance.StudentId);
            command.Parameters.AddWithValue("@SubjectId", attendance.SubjectId);
            command.Parameters.AddWithValue("@AttendanceDate", attendance.AttendanceDate.Date);
            command.Parameters.AddWithValue("@Status", attendance.Status);

            int rowsAffected = await command.ExecuteNonQueryAsync();

            return rowsAffected > 0;
        }

        // Convert database row into Attendance model
        private static Attendance MapAttendance(SqlDataReader reader)
        {
            return new Attendance
            {
                AttendanceId = reader.GetInt32(0),
                StudentId = reader.GetInt32(1),
                SubjectId = reader.GetInt32(2),
                AttendanceDate = reader.GetDateTime(3),
                Status = reader.GetString(4)
            };
        }
    }
}