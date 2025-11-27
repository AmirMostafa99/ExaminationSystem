using AutoMapper;
using ExaminationSystem.DTOs.InstructorDTOs;
using ExaminationSystem.Models;
using ExaminationSystem.Repositories.Abstract;
using ExaminationSystem.Services.Abstract;

namespace ExaminationSystem.Services.Implementation
{
    public class InstructorService : IInstructorService
    {
        private readonly IInstructorRepository _repo;
        private readonly IMapper _mapper;

        public InstructorService(IInstructorRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<IEnumerable<InstructorReadDto>> GetAllAsync()
        {
            var instructors = await _repo.GetAll();
            return _mapper.Map<IEnumerable<InstructorReadDto>>(instructors);
        }

        public async Task<InstructorReadDto?> GetByIdAsync(int id)
        {
            var instructor = await _repo.GetByID(id);
            if (instructor is null) return null;

            return _mapper.Map<InstructorReadDto>(instructor);
        }

        public async Task<int> CreateAsync(InstructorCreateDto dto)
        {
            var instructor = _mapper.Map<Instructor>(dto);
            await _repo.Add(instructor);
            return instructor.ID;
        }

        public async Task<bool> UpdateAsync(InstructorUpdateDto dto)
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

            await _repo.Delete(id); // soft-delete
            return true;
        }
    }
}
