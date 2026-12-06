
using StudentManagement.API.DTOs;
using StudentManagement.API.Models;

namespace StudentManagement.API.Interfaces
{
    public interface ITeacherSubjectRepository
    {
        Task<int> AssignSubjectAsync(AssignSubjectToTeacherDto assignment);

        Task<List<TeacherSubject>> GetAllAsync();

        Task<List<TeacherSubject>> GetByTeacherIdAsync(int teacherId);

        Task<bool> RemoveAssignmentAsync(int teacherSubjectId);
    }
}
