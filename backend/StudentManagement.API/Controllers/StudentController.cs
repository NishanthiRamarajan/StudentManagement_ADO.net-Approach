
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Data.SqlClient;

using StudentManagement.API.DTOs;
using StudentManagement.API.Interfaces;

namespace StudentManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Policy = "PasswordChanged")]
    public class StudentController : ControllerBase
    {
        private readonly IStudentService _studentService;

        public StudentController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        // ==========================================
        // GET ALL STUDENTS
        // GET: api/student
        // ==========================================
        [Authorize(Roles = "Student,Teacher,Admin")]
        [HttpGet]
        public async Task<IActionResult> GetAllStudents()
        {
            var students = await _studentService.GetAllStudentsAsync();

            return Ok(students);
        }

        // ==========================================
        // GET STUDENT BY ID
        // GET: api/student/2
        // ==========================================
        [Authorize(Roles = "Student,Teacher,Admin")]
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetStudentById(int id)
        {
            var student = await _studentService.GetStudentByIdAsync(id);

            if (student == null)
            {
                return NotFound(new
                {
                    message = "Student not found."
                });
            }

            return Ok(student);
        }

        // ==========================================
        // CREATE STUDENT (EXISTING CRUD)
        // POST: api/student
        // ==========================================
        [Authorize(Roles = "Teacher,Admin")]
        [HttpPost]
        public async Task<IActionResult> CreateStudent(
            [FromBody] CreateStudentDto student)
        {
            try
            {
                int studentId =
                    await _studentService.CreateStudentAsync(student);

                return StatusCode(201, new
                {
                    message = "Student created successfully!",
                    studentId = studentId
                });
            }
            catch (SqlException ex) when (
                ex.Number == 2601 || ex.Number == 2627)
            {
                return Conflict(new
                {
                    message = "Email or Register Number already exists."
                });
            }
        }

        // ==========================================
        // ADMIN CREATE STUDENT ACCOUNT
        // POST: api/student/admin-create
        // ==========================================
        [Authorize(Roles = "Admin")]
        [HttpPost("admin-create")]
        public async Task<IActionResult> CreateStudentByAdmin(
            [FromBody] AdminCreateStudentDto student)
        {
            try
            {
                var result =
                    await _studentService.CreateStudentByAdminAsync(student);

                return StatusCode(201, new
                {
                    message = "Student account created successfully!",
                    studentId = result.StudentId,
                    temporaryPassword = result.TemporaryPassword
                });
            }
            catch (SqlException ex) when (
                ex.Number == 2601 || ex.Number == 2627)
            {
                return Conflict(new
                {
                    message = "Email or Register Number already exists."
                });
            }
        }

        // ==========================================
        // UPDATE STUDENT
        // PUT: api/student/2
        // ==========================================
        [Authorize(Roles = "Teacher,Admin")]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateStudent(
            int id,
            [FromBody] UpdateStudentDto student)
        {
            try
            {
                bool updated =
                    await _studentService.UpdateStudentAsync(id, student);

                if (!updated)
                {
                    return NotFound(new
                    {
                        message = "Student not found."
                    });
                }

                return Ok(new
                {
                    message = "Student updated successfully!"
                });
            }
            catch (SqlException ex) when (
                ex.Number == 2601 || ex.Number == 2627)
            {
                return Conflict(new
                {
                    message = "Email or Register Number already exists."
                });
            }
        }

        // ==========================================
        // DELETE STUDENT
        // DELETE: api/student/2
        // ==========================================
        [Authorize(Roles = "Teacher,Admin")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            bool deleted =
                await _studentService.DeleteStudentAsync(id);

            if (!deleted)
            {
                return NotFound(new
                {
                    message = "Student not found."
                });
            }

            return Ok(new
            {
                message = "Student deleted successfully!"
            });
        }
    }
}
