namespace ExaminationSystem.Models
{
    public class Instructor : User
    {

        public string? FromUnivercity { get; set; }
        public ICollection<Course>? Courses { get; set; }
    }
}
