namespace StudentManagement.API.Models
{
    public class Examination
    {
        public int ExaminationId { get; set; }
        public int SubjectId { get; set; }
        public string ExamName { get; set; } = string.Empty;
        public DateTime ExamDate { get; set; }
        public decimal TotalMarks { get; set; }
    }
}