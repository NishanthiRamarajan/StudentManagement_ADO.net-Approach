using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using StudentManagement.API.Authentication;
using StudentManagement.API.DTOs;
using StudentManagement.API.Interfaces;

namespace StudentManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Policy = "PasswordChanged")]
    public class MarksController : ControllerBase
    {
        private readonly IMarksService _service;
        private readonly IStudentService _studentService;

        public MarksController(
            IMarksService service,
            IStudentService studentService)
        {
            _service = service;
            _studentService = studentService;
        }

        [Authorize(Roles = "Teacher,Admin")]
        [HttpPost]
        public async Task<IActionResult> EnterMarks(EnterMarksDto marks)
        {
            try
            {
                int id = await _service.EnterMarksAsync(marks);

                return StatusCode(201, new
                {
                    message = "Marks entered successfully.",
                    markId = id
                });
            }
            catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
            {
                return Conflict("Marks already exist for this student and examination.");
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                return BadRequest("Invalid StudentId or ExaminationId.");
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize(Roles = "Teacher,Admin")]
        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await _service.GetAllAsync());

        [Authorize(Roles = "Student,Teacher,Admin")]
        [HttpGet("student/{studentId}")]
        public async Task<IActionResult> GetByStudentId(int studentId)
        {
            if (studentId <= 0)
                return BadRequest("Invalid StudentId.");

            if (!await OwnershipHelper.CanAccessStudentAsync(
                    User, studentId, _studentService))
                return Forbid();

            return Ok(await _service.GetByStudentIdAsync(studentId));
        }

        [Authorize(Roles = "Teacher,Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, EnterMarksDto marks)
        {
            if (id <= 0)
                return BadRequest("Invalid MarkId.");

            try
            {
                bool updated = await _service.UpdateAsync(id, marks);

                if (!updated)
                    return NotFound("Mark record not found, or marks exceed total marks.");

                return Ok("Marks updated successfully.");
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                return BadRequest("Invalid StudentId or ExaminationId.");
            }
        }
    }
}