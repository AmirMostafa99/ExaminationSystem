using ExaminationSystem.DTOs.CourseDTOs;

namespace ExaminationSystem.Services.Abstract
{
    public interface ICourseService
    {
        Task<IEnumerable<CourseReadDto>> GetAllAsync();
        Task<CourseReadDto?> GetByIdAsync(int id);
        Task<int> CreateAsync(CourseCreateDto dto);
        Task<bool> UpdateAsync(CourseUpdateDto dto);
        Task<bool> DeleteAsync(int id); // soft delete
    }
}
