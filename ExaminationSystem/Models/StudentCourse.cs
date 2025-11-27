using System.ComponentModel.DataAnnotations.Schema;

namespace ExaminationSystem.Models
{
    public class StudentCourse
    {

        public int Id { get; set; }
        // Foreign Key
        [ForeignKey("Student")]
        public int? StudentId { get; set; }
        // Foreign Key
        [ForeignKey("Course")]
        public int? CourseId { get; set; }
        public Course? Course { get; set; }
        public Student? Student { get; set; }

    }
}
