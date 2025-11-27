using System.ComponentModel.DataAnnotations;

namespace ExaminationSystem.ViewModels.Course
{
    public class CourseUpdateVm
    {
        [Required]
        public int Id { get; set; }

        public string? Name { get; set; }
        public int? Hours { get; set; }
        public int? InstructorId { get; set; }
    }
}
