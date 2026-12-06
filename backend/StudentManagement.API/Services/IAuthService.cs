
using StudentManagement.API.DTOs;
using StudentManagement.API.Models;

namespace StudentManagement.API.Interfaces
{
    public interface IAuthService
    {
        Task<LoginUser?> AuthenticateAsync(LoginDto login);

        Task<bool> ChangePasswordAsync(
            string email,
            ChangePasswordDto changePassword
        );

        // Self registration (Designation = Teacher | Student)
        Task<(int Id, string Role)> RegisterAsync(RegisterDto register);
    }
}
