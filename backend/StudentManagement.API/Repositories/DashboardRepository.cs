using Microsoft.Data.SqlClient;
using StudentManagement.API.Data;
using StudentManagement.API.Interfaces;
using StudentManagement.API.Models;
using System.Data;

namespace StudentManagement.API.Repositories;

public class DashboardRepository : IDashboardRepository
{
    private readonly SqlConnectionFactory _factory;

    public DashboardRepository(SqlConnectionFactory factory)
    {
        _factory = factory;
    }

    public async Task<DashboardSummary> GetSummaryAsync()
    {
        await using var connection = _factory.CreateConnection();
        await connection.OpenAsync();

        const string sql = @"
            SELECT
                (SELECT COUNT(*) FROM Students) AS TotalStudents,
                (SELECT COUNT(*) FROM Teachers) AS TotalTeachers,
                (SELECT COUNT(*) FROM Subjects) AS TotalSubjects,
                (SELECT COUNT(*) FROM Examinations) AS TotalExaminations;";

        await using var command = new SqlCommand(sql, connection);
        await using var reader = await command.ExecuteReaderAsync();

        var result = new DashboardSummary();

        if (await reader.ReadAsync())
        {
            result.TotalStudents = reader.GetInt32(0);
            result.TotalTeachers = reader.GetInt32(1);
            result.TotalSubjects = reader.GetInt32(2);
            result.TotalExaminations = reader.GetInt32(3);
        }

        return result;
    }

    public async Task<AttendanceSummary> GetAttendanceSummaryAsync()
    {
        await using var connection = _factory.CreateConnection();
        await connection.OpenAsync();

        const string sql = @"
            SELECT
                COUNT(*) AS TotalRecords,
                ISNULL(SUM(CASE WHEN Status = 'Present' THEN 1 ELSE 0 END), 0) AS Present,
                ISNULL(SUM(CASE WHEN Status = 'Absent' THEN 1 ELSE 0 END), 0) AS Absent,
                ISNULL(SUM(CASE WHEN Status = 'Late' THEN 1 ELSE 0 END), 0) AS Late
            FROM Attendance;";

        await using var command = new SqlCommand(sql, connection);
        await using var reader = await command.ExecuteReaderAsync();

        var result = new AttendanceSummary();

        if (await reader.ReadAsync())
        {
            result.TotalRecords = reader.GetInt32(0);
            result.Present = reader.GetInt32(1);
            result.Absent = reader.GetInt32(2);
            result.Late = reader.GetInt32(3);

            result.AttendancePercentage = result.TotalRecords == 0
                ? 0
                : Math.Round(
                    (decimal)(result.Present + result.Late) /
                    result.TotalRecords * 100, 2);
        }

        return result;
    }

    public async Task<StudentOverview?> GetStudentOverviewAsync(int studentId)
    {
        await using var connection = _factory.CreateConnection();
        await connection.OpenAsync();

        const string sql = @"
            SELECT
                s.StudentId,
                u.Name,
                (SELECT COUNT(*)
                 FROM Attendance a
                 WHERE a.StudentId = s.StudentId) AS TotalAttendance,
                (SELECT COUNT(*)
                 FROM Attendance a
                 WHERE a.StudentId = s.StudentId
                   AND a.Status IN ('Present', 'Late')) AS PresentDays,
                (SELECT COUNT(*)
                 FROM Marks m
                 WHERE m.StudentId = s.StudentId) AS ExamsTaken,
                (SELECT AVG(m.MarksObtained)
                 FROM Marks m
                 WHERE m.StudentId = s.StudentId) AS AverageMarks
            FROM Students s
            INNER JOIN Users u ON s.UserId = u.UserId
            WHERE s.StudentId = @StudentId;";

        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@StudentId", SqlDbType.Int).Value = studentId;

        await using var reader = await command.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
            return null;

        int totalAttendance = reader.GetInt32(2);
        int presentDays = reader.GetInt32(3);

        return new StudentOverview
        {
            StudentId = reader.GetInt32(0),
            StudentName = reader.GetString(1),
            TotalAttendance = totalAttendance,
            PresentDays = presentDays,
            AttendancePercentage = totalAttendance == 0
                ? 0
                : Math.Round((decimal)presentDays / totalAttendance * 100, 2),
            ExamsTaken = reader.GetInt32(4),
            AverageMarks = reader.IsDBNull(5)
                ? 0
                : Math.Round(reader.GetDecimal(5), 2)
        };
    }
}