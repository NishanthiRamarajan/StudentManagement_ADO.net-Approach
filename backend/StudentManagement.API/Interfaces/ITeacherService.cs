
using StudentManagement.API.DTOs;
using StudentManagement.API.Models;

namespace StudentManagement.API.Interfaces
{
    public interface ITeacherService
    {
        Task<List<Teacher>> GetAllTeachersAsync();

        Task<Teacher?> GetTeacherByIdAsync(int id);

        Task<int> CreateTeacherAsync(CreateTeacherDto teacher);

        Task<bool> UpdateTeacherAsync(int id, UpdateTeacherDto teacher);

        Task<bool> DeleteTeacherAsync(int id);

        Task<(int TeacherId, string TemporaryPassword)>
            CreateTeacherByAdminAsync(AdminCreateTeacherDto teacher);
    }
}
