namespace ExaminationSystem.DTOs.CourseDTOs
{
    public class CourseReadDto
    {
        public int Id { get; set; }
        public string CourseName { get; set; } = null!;
        public int Hours { get; set; }
        public int InstructorId { get; set; }
    }
}
