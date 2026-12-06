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
    public class AttendanceController : ControllerBase
    {
        private readonly IAttendanceService _service;
        private readonly IStudentService _studentService;

        public AttendanceController(
            IAttendanceService service,
            IStudentService studentService)
        {
            _service = service;
            _studentService = studentService;
        }

        // Mark attendance
        [Authorize(Roles = "Teacher,Admin")]
        [HttpPost]
        public async Task<IActionResult> MarkAttendance(MarkAttendanceDto attendance)
        {
            try
            {
                int id = await _service.MarkAttendanceAsync(attendance);

                return StatusCode(201, new
                {
                    message = "Attendance marked successfully.",
                    attendanceId = id
                });
            }
            catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
            {
                return Conflict("Attendance already exists for this student, subject and date.");
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                return BadRequest("Invalid StudentId or SubjectId.");
            }
        }

        // Get all attendance
        [Authorize(Roles = "Teacher,Admin")]
        [HttpGet]
        public async Task<IActionResult> GetAllAttendance()
        {
            var records = await _service.GetAllAttendanceAsync();
            return Ok(records);
        }

        // Get attendance by student
        [Authorize(Roles = "Student,Teacher,Admin")]
        [HttpGet("student/{studentId}")]
        public async Task<IActionResult> GetStudentAttendance(int studentId)
        {
            if (studentId <= 0)
                return BadRequest("Invalid StudentId.");

            if (!await OwnershipHelper.CanAccessStudentAsync(
                    User, studentId, _studentService))
                return Forbid();

            var records = await _service.GetStudentAttendanceAsync(studentId);
            return Ok(records);
        }

        // Get attendance by date
        [Authorize(Roles = "Teacher,Admin")]
        [HttpGet("date/{date}")]
        public async Task<IActionResult> GetAttendanceByDate(DateTime date)
        {
            var records = await _service.GetAttendanceByDateAsync(date.Date);
            return Ok(records);
        }

        // Update attendance
        [Authorize(Roles = "Teacher,Admin")]
        [HttpPut("{attendanceId}")]
        public async Task<IActionResult> UpdateAttendance(
            int attendanceId,
            MarkAttendanceDto attendance)
        {
            if (attendanceId <= 0)
                return BadRequest("Invalid AttendanceId.");

            try
            {
                bool updated = await _service.UpdateAttendanceAsync(attendanceId, attendance);

                if (!updated)
                    return NotFound("Attendance record not found.");

                return Ok("Attendance updated successfully.");
            }
            catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
            {
                return Conflict("An attendance record already exists for this student, subject and date.");
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                return BadRequest("Invalid StudentId or SubjectId.");
            }
        }
    }
}