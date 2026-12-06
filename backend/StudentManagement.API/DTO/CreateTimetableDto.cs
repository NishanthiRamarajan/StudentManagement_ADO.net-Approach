using System.ComponentModel.DataAnnotations;

namespace StudentManagement.API.DTOs
{
    public class CreateTimetableDto
    {
        [Range(1, int.MaxValue)]
        public int StudentId { get; set; }

        [Range(1, int.MaxValue)]
        public int TeacherId { get; set; }

        [Range(1, int.MaxValue)]
        public int SubjectId { get; set; }

        [Required]
        [RegularExpression(
            "^(Monday|Tuesday|Wednesday|Thursday|Friday|Saturday|Sunday)$")]
        public string DayOfWeek { get; set; } = string.Empty;

        public TimeSpan StartTime { get; set; }

        public TimeSpan EndTime { get; set; }
    }
}