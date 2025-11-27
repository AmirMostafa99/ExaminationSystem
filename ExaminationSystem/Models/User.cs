namespace ExaminationSystem.Models
{
    public class User : BaseModel
    {

        public string? FullName { get; set; }

        public string? Email { get; set; }

        public string? Password { get; set; }

    }
}
