namespace ExaminationSystem.DTOs.InstructorDTOs
{
    public class InstructorUpdateDto
    {
        public int Id { get; set; }
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? Password { get; set; }
        public string? FromUnivercity { get; set; }
    }
}
