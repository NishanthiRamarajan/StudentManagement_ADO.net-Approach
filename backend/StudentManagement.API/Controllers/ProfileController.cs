using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentManagement.API.Authentication;
using StudentManagement.API.Interfaces;

namespace StudentManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Policy = "PasswordChanged")]
    public class ProfileController : ControllerBase
    {
        private readonly IPortalService _portal;
        private readonly IStudentService _studentService;

        public ProfileController(
            IPortalService portal,
            IStudentService studentService)
        {
            _portal = portal;
            _studentService = studentService;
        }

        // GET: api/profile/me  - the logged-in user's own full profile
        [Authorize(Roles = "Student,Teacher,Admin")]
        [HttpGet("me")]
        public async Task<IActionResult> GetMe()
        {
            string? claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(claim, out int userId))
                return Unauthorized(new { message = "Invalid token." });

            var profile = await _portal.GetMyProfileAsync(userId);

            return profile == null
                ? NotFound(new { message = "Profile not found." })
                : Ok(profile);
        }

        // GET: api/profile/student/5  - Teacher/Admin: any student; Student: only themselves
        [Authorize(Roles = "Student,Teacher,Admin")]
        [HttpGet("student/{studentId}")]
        public async Task<IActionResult> GetStudent(int studentId)
        {
            if (studentId <= 0)
                return BadRequest(new { message = "Invalid StudentId." });

            if (!await OwnershipHelper.CanAccessStudentAsync(
                    User, studentId, _studentService))
                return Forbid();

            var profile = await _portal.GetStudentProfileAsync(studentId);

            return profile == null
                ? NotFound(new { message = "Student not found." })
                : Ok(profile);
        }

        // GET: api/profile/teacher/3
        [Authorize(Roles = "Student,Teacher,Admin")]
        [HttpGet("teacher/{teacherId}")]
        public async Task<IActionResult> GetTeacher(int teacherId)
        {
            if (teacherId <= 0)
                return BadRequest(new { message = "Invalid TeacherId." });

            var profile = await _portal.GetTeacherProfileAsync(teacherId);

            return profile == null
                ? NotFound(new { message = "Teacher not found." })
                : Ok(profile);
        }
    }
}
