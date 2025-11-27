using System.ComponentModel.DataAnnotations;

namespace ExaminationSystem.ViewModels.Instructor
{
    public class InstructorUpdateVm
    {
        [Required]
        public int Id { get; set; }

        public string? FullName { get; set; }
        [EmailAddress]
        public string? Email { get; set; }
        public string? Password { get; set; }
        public string? FromUnivercity { get; set; }
    }
}
