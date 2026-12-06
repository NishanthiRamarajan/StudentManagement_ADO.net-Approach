using System.ComponentModel.DataAnnotations;

namespace StudentManagement.API.DTOs
{
    public class CreateExaminationDto
    {
        [Range(1, int.MaxValue)]
        public int SubjectId { get; set; }

        [Required]
        [StringLength(100)]
        public string ExamName { get; set; } = string.Empty;

        public DateTime ExamDate { get; set; }

        [Range(0.01, 999999.99)]
        public decimal TotalMarks { get; set; }
    }
}