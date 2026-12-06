
using StudentManagement.API.DTOs;
using StudentManagement.API.Models;

namespace StudentManagement.API.Interfaces
{
    public interface IStudentSubjectService
    {
        Task<int> EnrollStudentAsync(EnrollStudentDto enrollment);

        Task<List<StudentSubject>> GetAllEnrollmentsAsync();

        Task<List<StudentSubject>> GetStudentEnrollmentsAsync(int studentId);

        Task<bool> RemoveEnrollmentAsync(int studentSubjectId);
    }
}
