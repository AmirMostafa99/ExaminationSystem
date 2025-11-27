namespace ExaminationSystem.ViewModels.Course
{
    public class CourseReadVm
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public int Hours { get; set; }
        public int InstructorId { get; set; }
    }
}
