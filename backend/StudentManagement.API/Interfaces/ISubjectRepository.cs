
using StudentManagement.API.DTOs;
using StudentManagement.API.Models;

namespace StudentManagement.API.Interfaces
{
    public interface ISubjectRepository
    {
        Task<int> CreateAsync(CreateSubjectDto subject);

        Task<List<Subject>> GetAllAsync();

        Task<Subject?> GetByIdAsync(int id);

        Task<bool> UpdateAsync(int id, CreateSubjectDto subject);

        Task<bool> DeleteAsync(int id);
    }
}
