
using StudentManagement.API.DTOs;
using StudentManagement.API.Interfaces;
using StudentManagement.API.Models;

namespace StudentManagement.API.Services
{
    public class TeacherService : ITeacherService
    {
        private readonly ITeacherRepository _teacherRepository;

        public TeacherService(ITeacherRepository teacherRepository)
        {
            _teacherRepository = teacherRepository;
        }

        public Task<List<Teacher>> GetAllTeachersAsync()
        {
            return _teacherRepository.GetAllAsync();
        }

        public Task<Teacher?> GetTeacherByIdAsync(int id)
        {
            return _teacherRepository.GetByIdAsync(id);
        }

        public Task<int> CreateTeacherAsync(CreateTeacherDto teacher)
        {
            return _teacherRepository.CreateAsync(teacher);
        }

        public Task<bool> UpdateTeacherAsync(
            int id, UpdateTeacherDto teacher)
        {
            return _teacherRepository.UpdateAsync(id, teacher);
        }

        public Task<bool> DeleteTeacherAsync(int id)
        {
            return _teacherRepository.DeleteAsync(id);
        }

        public async Task<(int TeacherId, string TemporaryPassword)>
            CreateTeacherByAdminAsync(AdminCreateTeacherDto teacher)
        {
            string temporaryPassword =
                Convert.ToBase64String(
                    System.Security.Cryptography.RandomNumberGenerator.GetBytes(12));

            string passwordHash =
                BCrypt.Net.BCrypt.HashPassword(temporaryPassword);

            int teacherId =
                await _teacherRepository.CreateTeacherWithUserAsync(
                    teacher, passwordHash);

            return (teacherId, temporaryPassword);
        }
    }
}
