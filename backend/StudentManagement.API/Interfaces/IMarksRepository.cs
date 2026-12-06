using StudentManagement.API.DTOs;
using StudentManagement.API.Models;

namespace StudentManagement.API.Interfaces
{
    public interface IMarksRepository
    {
        Task<int> EnterMarksAsync(EnterMarksDto marks);
        Task<List<Mark>> GetAllAsync();
        Task<List<Mark>> GetByStudentIdAsync(int studentId);
        Task<bool> UpdateAsync(int id, EnterMarksDto marks);
    }
}