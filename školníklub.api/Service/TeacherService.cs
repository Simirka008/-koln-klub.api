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

        // Převod entity na bezpečné ResponseDto
        private static TeacherResponDto ToResponseDto(Teacher teacher)
        {
            return new TeacherResponDto
            {
                Id = teacher.Id,
                FirstName = teacher.FirstName,
                LastName = teacher.LastName
            };
        }

        public async Task<TeacherResponDto> CreateAsync(CreateTeacherDtos dto)
        {
            // Příklad vlastního validačního pravidla ve Service
            if (string.IsNullOrWhiteSpace(dto.FirstName))
                throw new ArgumentException("Jméno nesmí být prázdné.");

            // Ruční převod DTO na entitu
            Teacher teacher = new Teacher
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName
            };

            // Uložení přes repozitář (přidělí Id)
            Teacher created = await _repository.AddAsync(teacher);

            // Vrácení ResponseDto
            return ToResponseDto(created);
        }

        public async Task<TeacherResponDto?> UpdateAsync(int id, UpdateTeacherDtos dto)
        {
            // Příklad vlastního validačního pravidla při úpravě
            if (string.IsNullOrWhiteSpace(dto.LastName))
                throw new ArgumentException("Příjmení nesmí být prázdné.");

            // Převod UpdateDto na entitu
            Teacher teacher = new Teacher
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName
            };

            // Úprava v repozitáři
            Teacher? updated = await _repository.UpdateAsync(id, teacher);
            if (updated is null)
                return null;

            return ToResponseDto(updated);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            // Neplatné id rovnou odmítneme
            if (id <= 0)
                return false;

            return await _repository.DeleteAsync(id);
        }
    }
}
