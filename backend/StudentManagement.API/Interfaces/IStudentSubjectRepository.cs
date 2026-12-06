
using StudentManagement.API.DTOs;
using StudentManagement.API.Models;

namespace StudentManagement.API.Interfaces
{
    public interface IStudentSubjectRepository
    {
        Task<int> EnrollAsync(EnrollStudentDto enrollment);

        Task<List<StudentSubject>> GetAllAsync();

        Task<List<StudentSubject>> GetByStudentIdAsync(int studentId);

        Task<bool> RemoveEnrollmentAsync(int studentSubjectId);
    }
}
