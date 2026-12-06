using StudentManagement.API.DTOs;
using StudentManagement.API.Models;

namespace StudentManagement.API.Interfaces
{
    public interface IAttendanceRepository
    {
        Task<int> MarkAttendanceAsync(MarkAttendanceDto attendance);

        Task<List<Attendance>> GetAllAsync();

        Task<List<Attendance>> GetByStudentIdAsync(int studentId);

        Task<List<Attendance>> GetByDateAsync(DateTime date);

        Task<bool> UpdateAsync(int attendanceId, MarkAttendanceDto attendance);
    }
}