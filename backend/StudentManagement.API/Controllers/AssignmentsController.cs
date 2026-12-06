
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
    public class AssignmentsController : ControllerBase
    {
        private readonly IAssignmentService _assignmentService;

        public AssignmentsController(IAssignmentService assignmentService)
        {
            _assignmentService = assignmentService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateAssignment(CreateAssignmentDto assignment)
        {
            try
            {
                int assignmentId =
                    await _assignmentService.CreateAssignmentAsync(assignment);

                return CreatedAtAction(
                    nameof(GetAssignmentById),
                    new { id = assignmentId },
                    new
                    {
                        message = "Student assigned to teacher successfully.",
                        assignmentId
                    });
            }
            catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
            {
                return Conflict(new
                {
                    message = "This student is already assigned to this teacher."
                });
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                return BadRequest(new
                {
                    message = "Invalid StudentId or TeacherId. Check whether both records exist."
                });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAssignments()
        {
            var assignments =
                await _assignmentService.GetAllAssignmentsAsync();

            return Ok(assignments);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAssignmentById(int id)
        {
            if (id <= 0)
                return BadRequest(new { message = "Invalid assignment ID." });

            var assignment =
                await _assignmentService.GetAssignmentByIdAsync(id);

            if (assignment == null)
                return NotFound(new { message = "Assignment not found." });

            return Ok(assignment);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAssignment(int id)
        {
            if (id <= 0)
                return BadRequest(new { message = "Invalid assignment ID." });

            bool deleted =
                await _assignmentService.DeleteAssignmentAsync(id);

            if (!deleted)
                return NotFound(new { message = "Assignment not found." });

            return Ok(new
            {
                message = "Assignment deleted successfully."
            });
        }
    }
}
