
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
    public class TeacherSubjectsController : ControllerBase
    {
        private readonly ITeacherSubjectService _service;

        public TeacherSubjectsController(ITeacherSubjectService service)
        {
            _service = service;
        }

        // Assign a subject to a teacher
        [HttpPost]
        public async Task<IActionResult> AssignSubject(
            AssignSubjectToTeacherDto assignment)
        {
            try
            {
                int id = await _service.AssignSubjectAsync(assignment);

                return CreatedAtAction(
                    nameof(GetAllAssignments),
                    new
                    {
                        message = "Subject assigned to teacher successfully.",
                        teacherSubjectId = id
                    });
            }
            catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
            {
                return Conflict(new
                {
                    message = "This subject is already assigned to this teacher."
                });
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                return BadRequest(new
                {
                    message = "Invalid TeacherId or SubjectId. Verify both records exist."
                });
            }
        }

        // Get all teacher-subject assignments
        [HttpGet]
        public async Task<IActionResult> GetAllAssignments()
        {
            var assignments = await _service.GetAllAssignmentsAsync();

            return Ok(assignments);
        }

        // Get subjects assigned to a particular teacher
        [HttpGet("teacher/{teacherId}")]
        public async Task<IActionResult> GetTeacherSubjects(int teacherId)
        {
            if (teacherId <= 0)
                return BadRequest(new { message = "Invalid teacher ID." });

            var assignments =
                await _service.GetTeacherSubjectsAsync(teacherId);

            return Ok(assignments);
        }

        // Remove a teacher-subject assignment
        [HttpDelete("{id}")]
        public async Task<IActionResult> RemoveAssignment(int id)
        {
            if (id <= 0)
                return BadRequest(new { message = "Invalid assignment ID." });

            bool removed = await _service.RemoveAssignmentAsync(id);

            if (!removed)
                return NotFound(new { message = "Assignment not found." });

            return Ok(new
            {
                message = "Teacher-subject assignment removed successfully."
            });
        }
    }
}
