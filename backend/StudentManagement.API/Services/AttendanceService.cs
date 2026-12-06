using StudentManagement.API.DTOs;
using StudentManagement.API.Interfaces;
using StudentManagement.API.Models;

namespace StudentManagement.API.Services
{
    public class AttendanceService : IAttendanceService
    {
        private readonly IAttendanceRepository _repository;

        public AttendanceService(IAttendanceRepository repository)
        {
            _repository = repository;
        }

        public Task<int> MarkAttendanceAsync(MarkAttendanceDto attendance)
        {
            return _repository.MarkAttendanceAsync(attendance);
        }

        public Task<List<Attendance>> GetAllAttendanceAsync()
        {
            return _repository.GetAllAsync();
        }

        public Task<List<Attendance>> GetStudentAttendanceAsync(int studentId)
        {
            return _repository.GetByStudentIdAsync(studentId);
        }

        public Task<List<Attendance>> GetAttendanceByDateAsync(DateTime date)
        {
            return _repository.GetByDateAsync(date);
        }

        public Task<bool> UpdateAttendanceAsync(
            int attendanceId,
            MarkAttendanceDto attendance)
        {
            return _repository.UpdateAsync(attendanceId, attendance);
        }
    }
}