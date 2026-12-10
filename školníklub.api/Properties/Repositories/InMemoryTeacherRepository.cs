using školníklub.api.Entities;
using System.Xml.Linq;

namespace školníklub.api.Properties.Repositories
{

    public class InMemoryTeacherRepository : ItTeacherRepository
    {
        private readonly List<Teacher> _teachers = new();

        public Task<IEnumerable<Teacher>> GetAllAsync()
        {

            return Task.FromResult<IEnumerable<Teacher>>(_teachers);
        }

        public Task<Teacher?> GetByIdAsync(int id)
        {
            Teacher? found = _teachers.FirstOrDefault(t => t.Id == id);
            return Task.FromResult(found);
        }

        public Task<Teacher> AddAsync(Teacher teacher)
        {

            int maxId = 0;
            foreach (Teacher t in _teachers)
            {
                if (t.Id > maxId)
                    maxId = t.Id;
            }

            teacher.Id = maxId + 1;
            _teachers.Add(teacher);

            return Task.FromResult(teacher);
        }

        public Task<Teacher?> UpdateAsync(int id, Teacher teacher)
        {
            Teacher? existing = _teachers.FirstOrDefault(t => t.Id == id);
            if (existing is null)
                return Task.FromResult<Teacher?>(null);
            existing.FirstName = teacher.FirstName;
            existing.LastName = teacher.LastName;

            return Task.FromResult<Teacher?>(existing);
        }

        public Task<bool> DeleteAsync(int id)
        { 
            Teacher? found = _teachers.FirstOrDefault(t => t.Id == id);
            if (found is null)
                return Task.FromResult(false);

            _teachers.Remove(found);
            return Task.FromResult(true);
        }
    }
}
    
