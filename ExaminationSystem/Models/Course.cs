using System.ComponentModel.DataAnnotations.Schema;

namespace ExaminationSystem.Models
{
    public class Course : BaseModel
    {

        public string? Name { get; set; }
        public int? Hours { get; set; }

        // Foreign Key
        [ForeignKey("Instructor")]
        public int? InstructorId { get; set; }
        public Instructor? Instructor { get; set; }
        public ICollection<Exam>? Exams { get; set; }
        public ICollection<StudentCourse>? StudentCourses { get; set; }
    }
}
