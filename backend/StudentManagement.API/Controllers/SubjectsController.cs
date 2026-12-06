
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using StudentManagement.API.DTOs;
using StudentManagement.API.Interfaces;

namespace StudentManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Policy = "PasswordChanged")]
    public class SubjectsController : ControllerBase
    {
        private readonly ISubjectService _subjectService;

        public SubjectsController(ISubjectService subjectService)
        {
            _subjectService = subjectService;
        }

        [Authorize(Roles = "Teacher,Admin")]
        [HttpPost]
        public async Task<IActionResult> CreateSubject(CreateSubjectDto subject)
        {
            try
            {
                int subjectId =
                    await _subjectService.CreateSubjectAsync(subject);

                return CreatedAtAction(
                    nameof(GetSubjectById),
                    new { id = subjectId },
                    new
                    {
                        message = "Subject created successfully.",
                        subjectId
                    });
            }
            catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
            {
                return Conflict(new
                {
                    message = "Subject code already exists."
                });
            }
        }

        [Authorize(Roles = "Student,Teacher,Admin")]
        [HttpGet]
        public async Task<IActionResult> GetAllSubjects()
        {
            var subjects = await _subjectService.GetAllSubjectsAsync();

            return Ok(subjects);
        }

        [Authorize(Roles = "Student,Teacher,Admin")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetSubjectById(int id)
        {
            if (id <= 0)
                return BadRequest(new { message = "Invalid subject ID." });

            var subject = await _subjectService.GetSubjectByIdAsync(id);

            if (subject == null)
                return NotFound(new { message = "Subject not found." });

            return Ok(subject);
        }

        [Authorize(Roles = "Teacher,Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateSubject(
            int id, CreateSubjectDto subject)
        {
            if (id <= 0)
                return BadRequest(new { message = "Invalid subject ID." });

            try
            {
                bool updated =
                    await _subjectService.UpdateSubjectAsync(id, subject);

                if (!updated)
                    return NotFound(new { message = "Subject not found." });

                return Ok(new
                {
                    message = "Subject updated successfully."
                });
            }
            catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
            {
                return Conflict(new
                {
                    message = "Subject code already exists."
                });
            }
        }

        [Authorize(Roles = "Teacher,Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSubject(int id)
        {
            if (id <= 0)
                return BadRequest(new { message = "Invalid subject ID." });

            try
            {
                bool deleted =
                    await _subjectService.DeleteSubjectAsync(id);

                if (!deleted)
                    return NotFound(new { message = "Subject not found." });

                return Ok(new
                {
                    message = "Subject deleted successfully."
                });
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                return Conflict(new
                {
                    message = "This subject is linked to students or teachers and cannot be deleted."
                });
            }
        }
    }
}
