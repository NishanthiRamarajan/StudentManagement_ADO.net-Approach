using StudentManagement.API.DTOs;
using StudentManagement.API.Models;

namespace StudentManagement.API.Interfaces
{
    public interface IExaminationRepository
    {
        Task<int> CreateAsync(CreateExaminationDto exam);
        Task<List<Examination>> GetAllAsync();
        Task<Examination?> GetByIdAsync(int id);
        Task<bool> UpdateAsync(int id, UpdateExaminationDto exam);
        Task<bool> DeleteAsync(int id);
    }
}