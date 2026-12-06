using System.ComponentModel.DataAnnotations;

namespace StudentManagement.API.DTOs
{
    /// <summary>
    /// Self-registration. Required: Name, DOB, Designation, Email, Password.
    /// Optional fields are generated/defaulted when not supplied.
    /// </summary>
    public class RegisterDto
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        public DateTime DOB { get; set; }

        [Required]
        [RegularExpression("^(Teacher|Student)$",
            ErrorMessage = "Designation must be Teacher or Student.")]
        public string Designation { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MinLength(8)]
        public string Password { get; set; } = string.Empty;

        // Optional extras
        public string? RegisterNumber { get; set; }
        public string? EmployeeNumber { get; set; }
        public string? Department { get; set; }

        [Range(1, 5)]
        public int? Year { get; set; }
    }
}
