using školníklub.api.Entities;

namespace školníklub.api.Properties.Repositories
{
    public interface ItTeacherRepository
    {
       
            // Přidá nový záznam a přidělí mu Id
            Task<Teacher> AddAsync(Teacher teacher);

            // Upraví existující záznam podle Id, nebo vrátí null
            Task<Teacher?> UpdateAsync(int id, Teacher teacher);

            // Smaže záznam podle Id (true = smazáno, false = nenalezeno)
            Task<bool> DeleteAsync(int id);
        }
}
