
using StudentManagement.API.DTOs;
using StudentManagement.API.Models;

namespace StudentManagement.API.Interfaces
{
    public interface ISubjectService
    {
        Task<int> CreateSubjectAsync(CreateSubjectDto subject);

        Task<List<Subject>> GetAllSubjectsAsync();

        Task<Subject?> GetSubjectByIdAsync(int id);

        Task<bool> UpdateSubjectAsync(int id, CreateSubjectDto subject);

        Task<bool> DeleteSubjectAsync(int id);
    }
}
