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
    public class ExaminationsController : ControllerBase
    {
        private readonly IExaminationService _service;

        public ExaminationsController(IExaminationService service)
        {
            _service = service;
        }

        [Authorize(Roles = "Teacher,Admin")]
        [HttpPost]
        public async Task<IActionResult> Create(CreateExaminationDto exam)
        {
            try
            {
                int id = await _service.CreateAsync(exam);
                return StatusCode(201, new
                {
                    message = "Examination created successfully.",
                    examinationId = id
                });
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                return BadRequest("Invalid SubjectId.");
            }
        }

        [Authorize(Roles = "Student,Teacher,Admin")]
        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await _service.GetAllAsync());

        [Authorize(Roles = "Student,Teacher,Admin")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            if (id <= 0)
                return BadRequest("Invalid examination ID.");

            var exam = await _service.GetByIdAsync(id);

            return exam == null ? NotFound() : Ok(exam);
        }

        [Authorize(Roles = "Teacher,Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateExaminationDto exam)
        {
            if (id <= 0)
                return BadRequest("Invalid examination ID.");

            try
            {
                bool updated = await _service.UpdateAsync(id, exam);

                if (!updated)
                    return NotFound("Examination not found.");

                return Ok("Examination updated successfully.");
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                return BadRequest("Invalid SubjectId.");
            }
        }

        [Authorize(Roles = "Teacher,Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
                return BadRequest("Invalid examination ID.");

            try
            {
                bool deleted = await _service.DeleteAsync(id);

                if (!deleted)
                    return NotFound("Examination not found.");

                return Ok("Examination deleted successfully.");
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                return Conflict("This examination is being used by another record.");
            }
        }
    }
}