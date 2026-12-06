
using StudentManagement.API.DTOs;
using StudentManagement.API.Models;

namespace StudentManagement.API.Interfaces
{
    public interface IStudentRepository
    {
        Task<List<Student>> GetAllAsync();
        Task<Student?> GetByIdAsync(int id);

        Task<int> CreateAsync(CreateStudentDto student);
        Task<bool> UpdateAsync(int id, UpdateStudentDto student);
        Task<bool> DeleteAsync(int id);

        Task<int> CreateStudentWithUserAsync(
        AdminCreateStudentDto student,
        string passwordHash
        );

    }
}
