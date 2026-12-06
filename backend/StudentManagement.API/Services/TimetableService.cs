using StudentManagement.API.DTOs;
using StudentManagement.API.Interfaces;
using StudentManagement.API.Models;

namespace StudentManagement.API.Services
{
    public class TimetableService : ITimetableService
    {
        private readonly ITimetableRepository _repository;

        public TimetableService(ITimetableRepository repository)
        {
            _repository = repository;
        }

        public Task<int> CreateAsync(CreateTimetableDto timetable)
            => _repository.CreateAsync(timetable);

        public Task<List<Timetable>> GetAllAsync()
            => _repository.GetAllAsync();

        public Task<List<Timetable>> GetByStudentIdAsync(int studentId)
            => _repository.GetByStudentIdAsync(studentId);

        public Task<List<Timetable>> GetByTeacherIdAsync(int teacherId)
            => _repository.GetByTeacherIdAsync(teacherId);

        public Task<bool> UpdateAsync(int id, CreateTimetableDto timetable)
            => _repository.UpdateAsync(id, timetable);

        public Task<bool> DeleteAsync(int id)
            => _repository.DeleteAsync(id);
    }
}