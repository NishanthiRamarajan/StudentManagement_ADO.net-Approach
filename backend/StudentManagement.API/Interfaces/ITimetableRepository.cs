using StudentManagement.API.DTOs;
using StudentManagement.API.Models;

namespace StudentManagement.API.Interfaces
{
    public interface ITimetableRepository
    {
        Task<int> CreateAsync(CreateTimetableDto timetable);
        Task<List<Timetable>> GetAllAsync();
        Task<List<Timetable>> GetByStudentIdAsync(int studentId);
        Task<List<Timetable>> GetByTeacherIdAsync(int teacherId);
        Task<bool> UpdateAsync(int id, CreateTimetableDto timetable);
        Task<bool> DeleteAsync(int id);
    }
}