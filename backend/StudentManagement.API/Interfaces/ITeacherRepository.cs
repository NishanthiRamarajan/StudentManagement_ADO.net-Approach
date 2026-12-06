using StudentManagement.API.DTOs;
using StudentManagement.API.Models;

namespace StudentManagement.API.Interfaces
{
    public interface ITeacherRepository
    {
        Task<List<Teacher>> GetAllAsync();
        Task<Teacher?> GetByIdAsync(int id);
        Task<int> CreateAsync(CreateTeacherDto teacher);
        Task<bool> UpdateAsync(int id, UpdateTeacherDto teacher);
        Task<bool> DeleteAsync(int id);

        Task<int> CreateTeacherWithUserAsync(
        AdminCreateTeacherDto teacher,
        string passwordHash
        );
    }
}