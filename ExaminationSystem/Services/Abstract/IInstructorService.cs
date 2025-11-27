using ExaminationSystem.DTOs.InstructorDTOs;

namespace ExaminationSystem.Services.Abstract
{
    public interface IInstructorService
    {
        Task<IEnumerable<InstructorReadDto>> GetAllAsync();
        Task<InstructorReadDto?> GetByIdAsync(int id);
        Task<int> CreateAsync(InstructorCreateDto dto);
        Task<bool> UpdateAsync(InstructorUpdateDto dto);
        Task<bool> DeleteAsync(int id); // soft delete
    }
}
