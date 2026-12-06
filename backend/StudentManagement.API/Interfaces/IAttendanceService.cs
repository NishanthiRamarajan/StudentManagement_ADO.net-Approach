using StudentManagement.API.DTOs;
using StudentManagement.API.Models;

namespace StudentManagement.API.Interfaces
{
    public interface IAttendanceService
    {
        Task<int> MarkAttendanceAsync(MarkAttendanceDto attendance);

        Task<List<Attendance>> GetAllAttendanceAsync();

        Task<List<Attendance>> GetStudentAttendanceAsync(int studentId);

        Task<List<Attendance>> GetAttendanceByDateAsync(DateTime date);

        Task<bool> UpdateAttendanceAsync(
            int attendanceId,
            MarkAttendanceDto attendance);
    }
}