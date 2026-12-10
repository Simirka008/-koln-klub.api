using školníklub.api.Entities;

namespace školníklub.api.Properties.Repositories
{
    public interface ItTeacherRepository
    {

        Task<IEnumerable<Teacher>> GetAllAsync();

      
        Task<Teacher?> GetByIdAsync(int id);

        Task<Teacher> AddAsync(Teacher teacher);

        Task<Teacher?> UpdateAsync(int id, Teacher teacher);
        Task<bool> DeleteAsync(int id);
    }
}
