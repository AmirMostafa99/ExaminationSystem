namespace ExaminationSystem.DTOs.CourseDTOs
{
    public class CourseUpdateDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public int? Hours { get; set; }
        public int? InstructorId { get; set; }
    }
}
