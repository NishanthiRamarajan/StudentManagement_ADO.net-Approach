
using StudentManagement.API.Models;

namespace StudentManagement.API.Interfaces
{
    public interface IAuthRepository
    {
        Task<LoginUser?> GetUserForLoginAsync(string email);

        Task<bool> UpdatePasswordAsync(
            int userId,
            string passwordHash
        );

    }
}
