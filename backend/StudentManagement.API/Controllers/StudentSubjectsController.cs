using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using StudentManagement.API.DTOs;
using StudentManagement.API.Interfaces;

namespace StudentManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin", Policy = "PasswordChanged")]
    public class StudentSubjectsController : ControllerBase
    {
        private readonly IStudentSubjectService _service;

        public StudentSubjectsController(IStudentSubjectService service)
        {
            _service = service;
        }

        // Enroll a student in a subject
        [HttpPost]
        public async Task<IActionResult> EnrollStudent(EnrollStudentDto enrollment)
        {
            try
            {
                int id = await _service.EnrollStudentAsync(enrollment);

                return StatusCode(201, new
                {
                    message = "Student enrolled successfully.",
                    studentSubjectId = id
                });
            }
            catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
            {
                return Conflict("This student is already enrolled in this subject.");
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                return BadRequest("Invalid StudentId or SubjectId.");
            }
        }

        // Get all enrollments
        [HttpGet]
        public async Task<IActionResult> GetAllEnrollments()
        {
            var enrollments = await _service.GetAllEnrollmentsAsync();
            return Ok(enrollments);
        }

        // Get enrollments for a particular student
        [HttpGet("student/{studentId}")]
        public async Task<IActionResult> GetStudentEnrollments(int studentId)
        {
            if (studentId <= 0)
                return BadRequest("Invalid StudentId.");

            var enrollments = await _service.GetStudentEnrollmentsAsync(studentId);
            return Ok(enrollments);
        }

        // Remove an enrollment
        [HttpDelete("{studentSubjectId}")]
        public async Task<IActionResult> RemoveEnrollment(int studentSubjectId)
        {
            if (studentSubjectId <= 0)
                return BadRequest("Invalid enrollment ID.");

            bool deleted = await _service.RemoveEnrollmentAsync(studentSubjectId);

            if (!deleted)
                return NotFound("Enrollment not found.");

            return Ok("Enrollment removed successfully.");
        }
    }
}