
using System.ComponentModel.DataAnnotations;

namespace StudentManagement.API.DTOs
{
    public class CreateTeacherDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public DateTime DOB { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MinLength(8)]
        public string Password { get; set; } = string.Empty;

        [Required]
        public string EmployeeNumber { get; set; } = string.Empty;

        [Required]
        public string Department { get; set; } = string.Empty;
    }
}
