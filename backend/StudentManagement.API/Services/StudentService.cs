
using StudentManagement.API.DTOs;
using StudentManagement.API.Interfaces;
using StudentManagement.API.Models;
using StudentManagement.API.Repositories;

namespace StudentManagement.API.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _studentRepository;

        public StudentService(IStudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }

        // Get all students
        public async Task<List<Student>> GetAllStudentsAsync()
        {
            return await _studentRepository.GetAllAsync();
        }

        // Get student by ID
        public async Task<Student?> GetStudentByIdAsync(int id)
        {
            return await _studentRepository.GetByIdAsync(id);
        }

        // Create student
        public async Task<int> CreateStudentAsync(CreateStudentDto student)
        {
            return await _studentRepository.CreateAsync(student);
        }

        // Update student
        public async Task<bool> UpdateStudentAsync(
            int id,
            UpdateStudentDto student)
        {
            return await _studentRepository.UpdateAsync(id, student);
        }

        // Delete student
        public async Task<bool> DeleteStudentAsync(int id)
        {
            return await _studentRepository.DeleteAsync(id);
        }

        // Admin creates student with temporary password
        public async Task<(int StudentId, string TemporaryPassword)>
            CreateStudentByAdminAsync(AdminCreateStudentDto student)
        {
            // Generate a random temporary password
            string temporaryPassword =
                Convert.ToBase64String(
                    System.Security.Cryptography.RandomNumberGenerator.GetBytes(12)
                );

            // Hash password using BCrypt
            string passwordHash =
                BCrypt.Net.BCrypt.HashPassword(temporaryPassword);

            // Create User and Student records
            int studentId =
                await _studentRepository.CreateStudentWithUserAsync(
                    student,
                    passwordHash
                );

            return (studentId, temporaryPassword);
        }
    }
}
