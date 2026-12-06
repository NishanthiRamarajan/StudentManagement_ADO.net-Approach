
using StudentManagement.API.DTOs;
using StudentManagement.API.Interfaces;
using StudentManagement.API.Models;

namespace StudentManagement.API.Services
{
    public class TeacherSubjectService : ITeacherSubjectService
    {
        private readonly ITeacherSubjectRepository _repository;

        public TeacherSubjectService(
            ITeacherSubjectRepository repository)
        {
            _repository = repository;
        }

        public async Task<int> AssignSubjectAsync(
            AssignSubjectToTeacherDto assignment)
        {
            return await _repository.AssignSubjectAsync(assignment);
        }

        public async Task<List<TeacherSubject>> GetAllAssignmentsAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<List<TeacherSubject>> GetTeacherSubjectsAsync(
            int teacherId)
        {
            return await _repository.GetByTeacherIdAsync(teacherId);
        }

        public async Task<bool> RemoveAssignmentAsync(int teacherSubjectId)
        {
            return await _repository.RemoveAssignmentAsync(teacherSubjectId);
        }
    }
}
