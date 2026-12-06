
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Authorization;
using StudentManagement.API.DTOs;
using StudentManagement.API.Interfaces;

namespace StudentManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Policy = "PasswordChanged")]
    public class TeacherController : ControllerBase
    {
        private readonly ITeacherService _teacherService;

        public TeacherController(ITeacherService teacherService)
        {
            _teacherService = teacherService;
        }

        // GET: api/Teacher
        [Authorize(Roles = "Student,Teacher,Admin")]
        [HttpGet]
        public async Task<IActionResult> GetAllTeachers()
        {
            var teachers = await _teacherService.GetAllTeachersAsync();
            return Ok(teachers);
        }

        // GET: api/Teacher/1
        [Authorize(Roles = "Student,Teacher,Admin")]
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetTeacherById(int id)
        {
            var teacher = await _teacherService.GetTeacherByIdAsync(id);

            if (teacher == null)
                return NotFound(new { message = "Teacher not found." });

            return Ok(teacher);
        }

        // POST: api/Teacher
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> CreateTeacher(
            [FromBody] CreateTeacherDto teacher)
        {
            try
            {
                int teacherId =
                    await _teacherService.CreateTeacherAsync(teacher);

                return StatusCode(201, new
                {
                    message = "Teacher created successfully!",
                    teacherId = teacherId
                });
            }
            catch (SqlException ex) when (
                ex.Number == 2601 || ex.Number == 2627)
            {
                return Conflict(new
                {
                    message = "Email or Employee Number already exists."
                });
            }
        }

        // POST: api/Teacher/admin-create
        [HttpPost("admin-create")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateTeacherByAdmin(
            [FromBody] AdminCreateTeacherDto teacher)
        {
            try
            {
                var result =
                    await _teacherService.CreateTeacherByAdminAsync(teacher);

                return StatusCode(201, new
                {
                    message = "Teacher account created successfully!",
                    teacherId = result.TeacherId,
                    temporaryPassword = result.TemporaryPassword
                });
            }
            catch (SqlException ex) when (
                ex.Number == 2601 || ex.Number == 2627)
            {
                return Conflict(new
                {
                    message = "Email or Employee Number already exists."
                });
            }
        }

        // PUT: api/Teacher/1
        [Authorize(Roles = "Admin")]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateTeacher(
            int id, [FromBody] UpdateTeacherDto teacher)
        {
            try
            {
                bool updated =
                    await _teacherService.UpdateTeacherAsync(id, teacher);

                if (!updated)
                    return NotFound(new { message = "Teacher not found." });

                return Ok(new
                {
                    message = "Teacher updated successfully!"
                });
            }
            catch (SqlException ex) when (
                ex.Number == 2601 || ex.Number == 2627)
            {
                return Conflict(new
                {
                    message = "Email or Employee Number already exists."
                });
            }
        }

        // DELETE: api/Teacher/1
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteTeacher(int id)
        {
            bool deleted =
                await _teacherService.DeleteTeacherAsync(id);

            if (!deleted)
                return NotFound(new { message = "Teacher not found." });

            return Ok(new
            {
                message = "Teacher deleted successfully!"
            });
        }
    }
}
