
using StudentManagement.API.DTOs;
using StudentManagement.API.Models;

namespace StudentManagement.API.Interfaces
{
    public interface IAssignmentService
    {
        Task<int> CreateAssignmentAsync(CreateAssignmentDto assignment);
        Task<List<StudentTeacherAssignment>> GetAllAssignmentsAsync();
        Task<StudentTeacherAssignment?> GetAssignmentByIdAsync(int id);
        Task<bool> DeleteAssignmentAsync(int id);
    }
}
