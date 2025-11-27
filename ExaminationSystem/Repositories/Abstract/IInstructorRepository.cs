using ExaminationSystem.Models;

namespace ExaminationSystem.Repositories.Abstract
{
    public interface IInstructorRepository
    {
        Task<IEnumerable<Instructor>> GetAll();
        Task<Instructor?> GetByID(int id);
        Task<Instructor?> GetByIDWithTracking(int id);
        Task Add(Instructor instructor);
        Task Update(Instructor instructor);
        Task Delete(int id);
    }
}
