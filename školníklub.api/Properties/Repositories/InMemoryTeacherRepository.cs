using školníklub.api.Entities;
using System.Xml.Linq;

namespace školníklub.api.Properties.Repositories
{
    public class InMemoryTeacherRepository : ItTeacherRepository
    {
        private readonly List<Teacher> _teachers = new();

        public Task<Teacher> AddAsync(Teacher teacher)
        {
            // Najdeme aktuálně nejvyšší Id
            int maxId = 0;
            foreach (Teacher t in _teachers)
            {
                if (t.Id > maxId)
                    maxId = t.Id;
            }

            // Nové Id přiděluje repozitář, ne klient
            teacher.Id = maxId + 1;
            _teachers.Add(teacher);

            return Task.FromResult(teacher);
        }

        public Task<Teacher?> UpdateAsync(int id, Teacher teacher)
        {
            // Najdeme záznam podle id
            Teacher? existing = null;
            foreach (Teacher t in _teachers)
            {
                if (t.Id == id)
                {
                    existing = t;
                    break;
                }
            }

            // Pokud záznam neexistuje, vrátíme null
            if (existing is null)
                return Task.FromResult<Teacher?>(null);

            // Přepíšeme upravovaná pole, Id necháme původní
            existing.FirstName = teacher.FirstName;
            existing.LastName = teacher.LastName;

            return Task.FromResult<Teacher?>(existing);
        }

        public Task<bool> DeleteAsync(int id)
        {
            // Najdeme záznam podle id
            Teacher? found = null;
            foreach (Teacher t in _teachers)
            {
                if (t.Id == id)
                {
                    found = t;
                    break;
                }
            }

            // Záznam neexistuje -> vracíme false
            if (found is null)
                return Task.FromResult(false);

            // Odstraníme záznam a vrátíme true
            _teachers.Remove(found);
            return Task.FromResult(true);
        }
    }
