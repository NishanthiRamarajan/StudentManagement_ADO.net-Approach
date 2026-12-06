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
    public class TimetableController : ControllerBase
    {
        private readonly ITimetableService _service;
        private readonly IStudentService _studentService;

        public TimetableController(
            ITimetableService service,
            IStudentService studentService)
        {
            _service = service;
            _studentService = studentService;
        }

        [Authorize(Roles = "Teacher,Admin")]
        [HttpPost]
        public async Task<IActionResult> Create(CreateTimetableDto timetable)
        {
            try
            {
                int id = await _service.CreateAsync(timetable);

                return StatusCode(201, new
                {
                    message = "Timetable created successfully.",
                    timetableId = id
                });
            }
            catch (SqlException ex) when (ex.Number == 50001)
            {
                return Conflict(ex.Message);
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                return BadRequest("Invalid StudentId, TeacherId or SubjectId.");
            }
        }

        [Authorize(Roles = "Teacher,Admin")]
        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await _service.GetAllAsync());

        [Authorize(Roles = "Student,Teacher,Admin")]
        [HttpGet("student/{studentId}")]
        public async Task<IActionResult> GetByStudent(int studentId)
        {
            if (studentId <= 0)
                return BadRequest("Invalid StudentId.");

            if (!await OwnershipHelper.CanAccessStudentAsync(
                    User, studentId, _studentService))
                return Forbid();

            return Ok(await _service.GetByStudentIdAsync(studentId));
        }

        [Authorize(Roles = "Student,Teacher,Admin")]
        [HttpGet("teacher/{teacherId}")]
        public async Task<IActionResult> GetByTeacher(int teacherId)
            => teacherId <= 0
                ? BadRequest("Invalid TeacherId.")
                : Ok(await _service.GetByTeacherIdAsync(teacherId));

        [Authorize(Roles = "Teacher,Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, CreateTimetableDto timetable)
        {
            if (id <= 0)
                return BadRequest("Invalid TimetableId.");

            try
            {
                bool updated = await _service.UpdateAsync(id, timetable);

                return updated
                    ? Ok("Timetable updated successfully.")
                    : NotFound("Timetable not found.");
            }
            catch (SqlException ex) when (ex.Number == 50001)
            {
                return Conflict(ex.Message);
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                return BadRequest("Invalid StudentId, TeacherId or SubjectId.");
            }
        }

        [Authorize(Roles = "Teacher,Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
                return BadRequest("Invalid TimetableId.");

            bool deleted = await _service.DeleteAsync(id);

            return deleted
                ? Ok("Timetable deleted successfully.")
                : NotFound("Timetable not found.");
        }
    }
}