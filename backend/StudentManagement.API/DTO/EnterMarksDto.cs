using System.ComponentModel.DataAnnotations;

namespace StudentManagement.API.DTOs
{
    public class EnterMarksDto
    {
        [Range(1, int.MaxValue)]
        public int StudentId { get; set; }

        [Range(1, int.MaxValue)]
        public int ExaminationId { get; set; }

        [Range(0, 999999.99)]
        public decimal MarksObtained { get; set; }
    }
}