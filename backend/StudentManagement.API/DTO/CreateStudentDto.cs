
using System.ComponentModel.DataAnnotations;

namespace StudentManagement.API.DTOs
{
    public class CreateStudentDto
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
        public string RegisterNumber { get; set; } = string.Empty;

        [Required]
        public string Department { get; set; } = string.Empty;

        [Range(1, 5)]
        public int Year { get; set; }
    }
}
