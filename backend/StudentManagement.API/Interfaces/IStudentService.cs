
using StudentManagement.API.DTOs;
using StudentManagement.API.Models;

namespace StudentManagement.API.Interfaces
{
    public interface IStudentService
    {
        // Get all students
        Task<List<Student>> GetAllStudentsAsync();

        // Get student by ID
        Task<Student?> GetStudentByIdAsync(int id);

        // Create student
        Task<int> CreateStudentAsync(CreateStudentDto student);

        // Update student
        Task<bool> UpdateStudentAsync(
            int id,
            UpdateStudentDto student
        );

        // Delete student
        Task<bool> DeleteStudentAsync(int id);

        // Admin creates student account with temporary password
        Task<(int StudentId, string TemporaryPassword)>
            CreateStudentByAdminAsync(AdminCreateStudentDto student);
    }
}
