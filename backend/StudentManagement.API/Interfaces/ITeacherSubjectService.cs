
using StudentManagement.API.DTOs;
using StudentManagement.API.Models;

namespace StudentManagement.API.Interfaces
{
    public interface ITeacherSubjectService
    {
        Task<int> AssignSubjectAsync(AssignSubjectToTeacherDto assignment);

        Task<List<TeacherSubject>> GetAllAssignmentsAsync();

        Task<List<TeacherSubject>> GetTeacherSubjectsAsync(int teacherId);

        Task<bool> RemoveAssignmentAsync(int teacherSubjectId);
    }
}
