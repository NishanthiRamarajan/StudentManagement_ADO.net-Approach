using StudentManagement.API.DTOs;
using StudentManagement.API.Interfaces;
using StudentManagement.API.Models;

namespace StudentManagement.API.Services
{
    public class ExaminationService : IExaminationService
    {
        private readonly IExaminationRepository _repository;

        public ExaminationService(IExaminationRepository repository)
        {
            _repository = repository;
        }

        public Task<int> CreateAsync(CreateExaminationDto exam)
            => _repository.CreateAsync(exam);

        public Task<List<Examination>> GetAllAsync()
            => _repository.GetAllAsync();

        public Task<Examination?> GetByIdAsync(int id)
            => _repository.GetByIdAsync(id);

        public Task<bool> UpdateAsync(int id, UpdateExaminationDto exam)
            => _repository.UpdateAsync(id, exam);

        public Task<bool> DeleteAsync(int id)
            => _repository.DeleteAsync(id);
    }
}