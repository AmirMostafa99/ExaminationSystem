namespace ExaminationSystem.ViewModels.Instructor
{
    public class InstructorReadVm
    {
        public int Id { get; set; }
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string FromUnivercity { get; set; } = null!;
    }
}
