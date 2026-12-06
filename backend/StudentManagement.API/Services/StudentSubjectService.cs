using StudentManagement.API.DTOs;
using StudentManagement.API.Interfaces;
using StudentManagement.API.Models;

namespace StudentManagement.API.Services
{
    public class StudentSubjectService : IStudentSubjectService
    {
        private readonly IStudentSubjectRepository _repository;

        public StudentSubjectService(IStudentSubjectRepository repository)
        {
            _repository = repository;
        }

        public Task<int> EnrollStudentAsync(EnrollStudentDto enrollment)
        {
            return _repository.EnrollAsync(enrollment);
        }

        public Task<List<StudentSubject>> GetAllEnrollmentsAsync()
        {
            return _repository.GetAllAsync();
        }

        public Task<List<StudentSubject>> GetStudentEnrollmentsAsync(int studentId)
        {
            return _repository.GetByStudentIdAsync(studentId);
        }

        public Task<bool> RemoveEnrollmentAsync(int studentSubjectId)
        {
            return _repository.RemoveEnrollmentAsync(studentSubjectId);
        }
    }
}