using ExaminationSystem.Data;
using ExaminationSystem.Models;
using ExaminationSystem.Repositories.Abstract;
using Microsoft.EntityFrameworkCore;

namespace ExaminationSystem.Repositories.Implementation
{
    public class InstructorRepository : GeneralRepository<Instructor>, IInstructorRepository
    {
        private readonly Context _context;

        public InstructorRepository(Context context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Instructor>> GetAll()
        {
            return await _context.Instructors
                                 .Where(i => i.IsDeleted == false || i.IsDeleted == null)
                                 .ToListAsync();
        }

        public async Task<Instructor?> GetByID(int id)
        {
            return await _context.Instructors
                                 .Where(c => c.ID == id && (c.IsDeleted == false || c.IsDeleted == null))
                                 .FirstOrDefaultAsync();
        }

        public async Task<Instructor?> GetByIDWithTracking(int id)
        {
            return await _context.Instructors
                                 .AsTracking()
                                 .Where(c => c.ID == id && (c.IsDeleted == false || c.IsDeleted == null))
                                 .FirstOrDefaultAsync();
        }

        public async Task Add(Instructor instructor)
        {
            await _context.Instructors.AddAsync(instructor);
            await _context.SaveChangesAsync();
        }

        public async Task Update(Instructor instructor)
        {
            _context.Instructors.Update(instructor);
            await _context.SaveChangesAsync();
        }

        public async Task Delete(int id)
        {
            var entity = await GetByIDWithTracking(id);
            if (entity is null) return;
            entity.IsDeleted = true;
            await _context.SaveChangesAsync();
        }
    }
}
