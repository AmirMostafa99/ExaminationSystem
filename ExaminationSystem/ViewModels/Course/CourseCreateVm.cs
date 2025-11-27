namespace ExaminationSystem.ViewModels.Course
{
    public class CourseCreateVm
    {
        public string Name { get; set; } = null!;

        public int Hours { get; set; }

        public int InstructorId { get; set; }
    }
}
