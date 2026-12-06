using StudentManagement.API.DTOs;
using StudentManagement.API.Interfaces;
using StudentManagement.API.Models;

namespace StudentManagement.API.Services
{
    public class AuthService : IAuthService
    {
        private readonly IAuthRepository _authRepository;
        private readonly IStudentRepository _studentRepository;
        private readonly ITeacherRepository _teacherRepository;

        public AuthService(
            IAuthRepository authRepository,
            IStudentRepository studentRepository,
            ITeacherRepository teacherRepository)
        {
            _authRepository = authRepository;
            _studentRepository = studentRepository;
            _teacherRepository = teacherRepository;
        }

        public async Task<LoginUser?> AuthenticateAsync(LoginDto login)
        {
            var user = await _authRepository.GetUserForLoginAsync(login.Email);

            if (user == null)
                return null;

            bool isPasswordValid =
                BCrypt.Net.BCrypt.Verify(login.Password, user.PasswordHash);

            if (!isPasswordValid)
                return null;

            return user;
        }

        public async Task<bool> ChangePasswordAsync(
            string email,
            ChangePasswordDto changePassword)
        {
            var user = await _authRepository.GetUserForLoginAsync(email);

            if (user == null)
                return false;

            bool isPasswordValid =
                BCrypt.Net.BCrypt.Verify(
                    changePassword.CurrentPassword,
                    user.PasswordHash);

            if (!isPasswordValid)
                return false;

            string newPasswordHash =
                BCrypt.Net.BCrypt.HashPassword(changePassword.NewPassword);

            return await _authRepository.UpdatePasswordAsync(
                user.UserId,
                newPasswordHash);
        }

        public async Task<(int Id, string Role)> RegisterAsync(RegisterDto register)
        {
            if (register == null)
                throw new ArgumentNullException(nameof(register));

            string department = string.IsNullOrWhiteSpace(register.Department)
                ? "General"
                : register.Department!;

            if (register.Designation == "Student")
            {
                var student = new CreateStudentDto
                {
                    Name = register.Name,
                    DOB = register.DOB,
                    Email = register.Email,
                    Password = register.Password,
                    RegisterNumber = string.IsNullOrWhiteSpace(register.RegisterNumber)
                        ? GenerateCode("STU")
                        : register.RegisterNumber!,
                    Department = department,
                    Year = register.Year ?? 1
                };

                int studentId = await _studentRepository.CreateAsync(student);
                return (studentId, "Student");
            }

            if (register.Designation == "Teacher")
            {
                var teacher = new CreateTeacherDto
                {
                    Name = register.Name,
                    DOB = register.DOB,
                    Email = register.Email,
                    Password = register.Password,
                    EmployeeNumber = string.IsNullOrWhiteSpace(register.EmployeeNumber)
                        ? GenerateCode("EMP")
                        : register.EmployeeNumber!,
                    Department = department
                };

                int teacherId = await _teacherRepository.CreateAsync(teacher);
                return (teacherId, "Teacher");
            }

            throw new ArgumentException("Designation must be Teacher or Student.");
        }

        private static string GenerateCode(string prefix)
            => prefix + Guid.NewGuid().ToString("N")[..8].ToUpperInvariant();
    }
}
