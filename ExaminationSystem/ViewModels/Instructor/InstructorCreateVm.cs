using System.ComponentModel.DataAnnotations;

namespace ExaminationSystem.ViewModels.Instructor
{
    public class InstructorCreateVm
    {
        [Required]
        public string FullName { get; set; } = null!;

        [Required, EmailAddress]
        public string Email { get; set; } = null!;

        [Required]
        public string Password { get; set; } = null!;

        [Required]
        public string FromUnivercity { get; set; } = null!;
    }
}
