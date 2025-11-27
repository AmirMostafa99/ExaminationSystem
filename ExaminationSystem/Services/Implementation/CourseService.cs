using AutoMapper;
using ExaminationSystem.DTOs.CourseDTOs;
using ExaminationSystem.Models;
using ExaminationSystem.Repositories.Abstract;
using ExaminationSystem.Services.Abstract;

namespace ExaminationSystem.Services.Implementation
{
    public class CourseService : ICourseService
    {
        private readonly ICourseRepository _repo;
        private readonly IMapper _mapper;

        public CourseService(ICourseRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<IEnumerable<CourseReadDto>> GetAllAsync()
        {
            var courses = await _repo.GetAll();
            return _mapper.Map<IEnumerable<CourseReadDto>>(courses);
        }

        public async Task<CourseReadDto?> GetByIdAsync(int id)
        {
            var course = await _repo.GetByID(id);
            if (course is null) return null;

            return _mapper.Map<CourseReadDto>(course);
        }

        public async Task<int> CreateAsync(CourseCreateDto dto)
        {
            var course = _mapper.Map<Course>(dto);
            course.CreatedAt = DateTime.UtcNow;

            await _repo.Add(course);
            return course.ID;
        }

        public async Task<bool> UpdateAsync(CourseUpdateDto dto)
        {
            var existing = await _repo.GetByIDWithTracking(dto.Id);
            if (existing is null) return false;

            _mapper.Map(dto, existing);

            await _repo.Update(existing);
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _repo.GetByIDWithTracking(id);
            if (existing is null) return false;

            await _repo.Delete(id); // soft delete
            return true;
        }
    }
}
