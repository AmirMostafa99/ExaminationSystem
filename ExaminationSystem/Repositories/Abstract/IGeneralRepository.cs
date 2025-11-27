using ExaminationSystem.Models;

namespace ExaminationSystem.Repositories.Abstract
{
    public interface IGeneralRepository<T> where T : BaseModel
    {
        IQueryable<T> GetAll();
        Task<T> GetByID(int id);
        Task<T> GetByIDWithTracking(int id);
        Task Add(T entity);
        Task Update(T entity);
        Task Delete(int id);
        void UpdateInclude(T entity, params string[] modifiedParams);
    }
}
