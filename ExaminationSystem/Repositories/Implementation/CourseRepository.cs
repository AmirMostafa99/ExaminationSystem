using ExaminationSystem.Data;
using ExaminationSystem.Models;
using ExaminationSystem.Repositories.Abstract;
using Microsoft.EntityFrameworkCore;

namespace ExaminationSystem.Repositories.Implementation
{
    public class CourseRepository : GeneralRepository<Course>, ICourseRepository
    {
        private readonly Context _context;

        public CourseRepository(Context context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Course>> GetAll()
        {
            var results = await _context.Courses
                .Where(c => c.IsDeleted == false || c.IsDeleted == null)
                .ToListAsync();
            return results;
        }

        public async Task<Course?> GetByID(int id)
        {
            return await _context.Courses
                .Where(c => c.ID == id && (c.IsDeleted == false || c.IsDeleted == null))
                .FirstOrDefaultAsync();
        }

        public async Task<Course?> GetByIDWithTracking(int id)
        {
            return await _context.Courses
                .AsTracking()
                .Where(c => c.ID == id && (c.IsDeleted == false || c.IsDeleted == null))
                .FirstOrDefaultAsync();
        }

        public async Task Add(Course course)
        {
            await _context.Courses.AddAsync(course);
            await _context.SaveChangesAsync();
        }

        public async Task Update(Course course)
        {
            _context.Courses.Update(course);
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
