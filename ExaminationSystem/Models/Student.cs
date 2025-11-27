namespace ExaminationSystem.Models
{
    public class Student : User
    {
        public string? level { get; set; }
        public bool? isgraduated { get; set; }
        public ICollection<StudentCourse>? StudentCourses { get; set; }

    }
}
