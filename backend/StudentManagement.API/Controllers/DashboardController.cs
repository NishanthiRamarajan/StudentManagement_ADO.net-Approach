using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentManagement.API.Interfaces;

namespace StudentManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin", Policy = "PasswordChanged")]
public class DashboardController : ControllerBase
{
    private readonly IDashboardService _service;

    public DashboardController(IDashboardService service)
    {
        _service = service;
    }

    [HttpGet("summary")]
    public async Task<IActionResult> GetSummary()
    {
        var result = await _service.GetSummaryAsync();
        return Ok(result);
    }

    [HttpGet("attendance-summary")]
    public async Task<IActionResult> GetAttendanceSummary()
    {
        var result = await _service.GetAttendanceSummaryAsync();
        return Ok(result);
    }

    [HttpGet("student/{studentId:int}")]
    public async Task<IActionResult> GetStudentOverview(int studentId)
    {
        if (studentId <= 0)
            return BadRequest("Invalid student ID.");

        var result = await _service.GetStudentOverviewAsync(studentId);

        if (result == null)
            return NotFound("Student not found.");

        return Ok(result);
    }
}