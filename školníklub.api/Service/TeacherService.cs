using školníklub.api.Dtos;
using školníklub.api.Entities;
using školníklub.api.Properties.Repositories;

namespace školníklub.api.Service
{

    public class TeacherService
    {
        private readonly ItTeacherRepository _repository;

        public TeacherService(ItTeacherRepository repository)
        {
            _repository = repository;
        }

        private static TeacherResponDto ToResponseDto(Teacher teacher)
        {
            return new TeacherResponDto
            {
                Id = teacher.Id,
                FirstName = teacher.FirstName,
                LastName = teacher.LastName
            };
        }

        public async Task<IEnumerable<TeacherResponDto>> GetAllAsync()
        {
            IEnumerable<Teacher> teachers = await _repository.GetAllAsync();
            return teachers.Select(ToResponseDto);
        }

        public async Task<TeacherResponDto?> GetByIdAsync(int id)
        {
            if (id <= 0)
                return null;

            Teacher? teacher = await _repository.GetByIdAsync(id);
            if (teacher is null)
                return null;

            return ToResponseDto(teacher);
        }

        public async Task<TeacherResponDto> CreateAsync(CreateTeacherDtos dto)
        {
            string firstName = dto.FirstName.Trim();
            string lastName = dto.LastName.Trim();

            IEnumerable<Teacher> existingTeachers = await _repository.GetAllAsync();
            bool duplicate = existingTeachers.Any(t =>
                string.Equals(t.FirstName.Trim(), firstName, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(t.LastName.Trim(), lastName, StringComparison.OrdinalIgnoreCase));

            if (duplicate)
                throw new ArgumentException("Učitel se stejným jménem a příjmením už existuje.");

            Teacher teacher = new Teacher
            {
                FirstName = firstName,
                LastName = lastName
            };

            Teacher created = await _repository.AddAsync(teacher);
            return ToResponseDto(created);
        }

        public async Task<TeacherResponDto?> UpdateAsync(int id, UpdateTeacherDtos dto)
        {
            if (id <= 0)
                return null;

            string firstName = dto.FirstName.Trim();
            string lastName = dto.LastName.Trim();
            IEnumerable<Teacher> existingTeachers = await _repository.GetAllAsync();
            bool duplicate = existingTeachers.Any(t =>
                t.Id != id &&
                string.Equals(t.FirstName.Trim(), firstName, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(t.LastName.Trim(), lastName, StringComparison.OrdinalIgnoreCase));

            if (duplicate)
                throw new ArgumentException("Jiný učitel se stejným jménem a příjmením už existuje.");

            Teacher teacher = new Teacher
            {
                FirstName = firstName,
                LastName = lastName
            };

            Teacher? updated = await _repository.UpdateAsync(id, teacher);
            if (updated is null)
                return null;

            return ToResponseDto(updated);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            if (id <= 0)
                return false;

            return await _repository.DeleteAsync(id);
        }
    }
}

