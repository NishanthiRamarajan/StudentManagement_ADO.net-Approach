using System.ComponentModel.DataAnnotations;

namespace StudentManagement.API.DTOs
{
    public class MarkAttendanceDto
    {
        [Range(1, int.MaxValue)]
        public int StudentId { get; set; }

        [Range(1, int.MaxValue)]
        public int SubjectId { get; set; }

        [Required]
        public DateTime AttendanceDate { get; set; }

        [Required]
        [RegularExpression("^(Present|Absent|Late)$",
            ErrorMessage = "Status must be Present, Absent, or Late.")]
        public string Status { get; set; } = string.Empty;
    }
}