using StudentManagement.API.DTOs;
using StudentManagement.API.Interfaces;
using StudentManagement.API.Models;

namespace StudentManagement.API.Services
{
    public class MarksService : IMarksService
    {
        private readonly IMarksRepository _repository;

        public MarksService(IMarksRepository repository)
        {
            _repository = repository;
        }

        public Task<int> EnterMarksAsync(EnterMarksDto marks)
            => _repository.EnterMarksAsync(marks);

        public Task<List<Mark>> GetAllAsync()
            => _repository.GetAllAsync();

        public Task<List<Mark>> GetByStudentIdAsync(int studentId)
            => _repository.GetByStudentIdAsync(studentId);

        public Task<bool> UpdateAsync(int id, EnterMarksDto marks)
            => _repository.UpdateAsync(id, marks);
    }
}