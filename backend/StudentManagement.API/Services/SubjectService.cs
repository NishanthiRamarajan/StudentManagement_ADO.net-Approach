
using StudentManagement.API.DTOs;
using StudentManagement.API.Interfaces;
using StudentManagement.API.Models;

namespace StudentManagement.API.Services
{
    public class SubjectService : ISubjectService
    {
        private readonly ISubjectRepository _subjectRepository;

        public SubjectService(ISubjectRepository subjectRepository)
        {
            _subjectRepository = subjectRepository;
        }

        public async Task<int> CreateSubjectAsync(CreateSubjectDto subject)
        {
            return await _subjectRepository.CreateAsync(subject);
        }

        public async Task<List<Subject>> GetAllSubjectsAsync()
        {
            return await _subjectRepository.GetAllAsync();
        }

        public async Task<Subject?> GetSubjectByIdAsync(int id)
        {
            return await _subjectRepository.GetByIdAsync(id);
        }

        public async Task<bool> UpdateSubjectAsync(int id, CreateSubjectDto subject)
        {
            return await _subjectRepository.UpdateAsync(id, subject);
        }

        public async Task<bool> DeleteSubjectAsync(int id)
        {
            return await _subjectRepository.DeleteAsync(id);
        }
    }
}
