using System.Security.Claims;
using StudentManagement.API.Interfaces;

namespace StudentManagement.API.Authentication
{
    /// <summary>
    /// Students may only read their own records (marks, attendance, timetable).
    /// Teachers and Admins may read any student's records.
    /// </summary>
    public static class OwnershipHelper
    {
        public static async Task<bool> CanAccessStudentAsync(
            ClaimsPrincipal user,
            int studentId,
            IStudentService studentService)
        {
            if (!user.IsInRole("Student"))
                return true;

            var claim = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(claim, out int userId))
                return false;

            var student = await studentService.GetStudentByIdAsync(studentId);

            return student != null && student.UserId == userId;
        }
    }
}
