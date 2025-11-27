namespace ExaminationSystem.DTOs.CourseDTOs
{
    public class CourseCreateDto
    {
        public string Name { get; set; } = null!;
        public int Hours { get; set; }
        public int InstructorId { get; set; }
    }
}
