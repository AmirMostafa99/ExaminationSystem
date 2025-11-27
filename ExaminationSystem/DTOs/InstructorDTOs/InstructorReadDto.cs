namespace ExaminationSystem.DTOs.InstructorDTOs
{
    public class InstructorReadDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string? FromUnivercity { get; set; }
    }
}
