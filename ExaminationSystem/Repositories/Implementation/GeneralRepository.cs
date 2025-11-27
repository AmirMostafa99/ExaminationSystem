using ExaminationSystem.Data;
using ExaminationSystem.Models;
using ExaminationSystem.Repositories.Abstract;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace ExaminationSystem.Repositories.Implementation
{
    public class GeneralRepository<T> : IGeneralRepository<T> where T : BaseModel
    {
        private readonly Context _context;
        private readonly DbSet<T> _dbSet;

        public GeneralRepository(Context context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }

        public IQueryable<T> GetAll()
        {
            return _dbSet.Where(x => x.IsDeleted == false || x.IsDeleted == null);
        }

        public async Task<T> GetByID(int id)
        {
            return await _dbSet.FirstOrDefaultAsync(c => c.ID == id);
        }

        public async Task<T> GetByIDWithTracking(int id)
        {
            return await _dbSet.AsTracking().FirstOrDefaultAsync(c => c.ID == id);
        }

        public async Task Add(T entity)
        {
            await _dbSet.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task Update(T entity)
        {
            _dbSet.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task Delete(int id)
        {
            var entity = await GetByIDWithTracking(id);
            entity.IsDeleted = true;
            await _context.SaveChangesAsync();
        }

        public void UpdateInclude(T entity, params string[] modifiedParams)
        {
            var local = _dbSet.Local.FirstOrDefault(x => x.ID == entity.ID);
            EntityEntry<T> entry;

            if (local == null)
            {
                entry = _context.Entry(entity);
            }
            else
            {
                entry = _context.Entry(local);
            }

            foreach (var prop in modifiedParams)
            {
                entry.Property(prop).IsModified = true;
            }

            _context.SaveChanges();
        }
    }
}
