
using StudentManagement.API.DTOs;
using StudentManagement.API.Models;

namespace StudentManagement.API.Interfaces
{
    public interface IAssignmentRepository
    {
        Task<int> CreateAsync(CreateAssignmentDto assignment);

        Task<List<StudentTeacherAssignment>> GetAllAsync();

        Task<StudentTeacherAssignment?> GetByIdAsync(int id);

        Task<bool> DeleteAsync(int id);
    }
}
