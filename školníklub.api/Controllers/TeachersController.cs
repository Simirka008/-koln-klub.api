using Microsoft.AspNetCore.Mvc;
using školníklub.api.Dtos;
using školníklub.api.Entities;
using školníklub.api.Service;

namespace školníklub.api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TeachersController : ControllerBase
    {
        private readonly TeacherService _service;

        public TeachersController(TeacherService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<ActionResult<TeacherResponDto>> Create(CreateTeacherDtos dto)
        {
            try
            {
                // Vytvoří záznam přes Service
                TeacherResponDto created = await _service.CreateAsync(dto);

                // Vrátí 201 Created a odkaz na metodu GetById (uprav název, pokud se tvoje GET-by-id metoda jmenuje jinak)
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
            }
            catch (ArgumentException ex)
            {
                // Vlastní validační chyba -> 400 Bad Request
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<TeacherResponDto>> Update(int id, UpdateTeacherDtos dto)
        {
            try
            {
                TeacherResponDto? updated = await _service.UpdateAsync(id, dto);

                // Záznam neexistuje -> 404 Not Found
                if (updated is null)
                    return NotFound();

                // Úspěšná úprava -> 200 OK s upraveným záznamem
                return Ok(updated);
            }
            catch (ArgumentException ex)
            {
                // Vlastní validační chyba -> 400 Bad Request
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            bool deleted = await _service.DeleteAsync(id);

            // Záznam neexistuje -> 404 Not Found
            if (!deleted)
                return NotFound();

            // Úspěšně smazáno -> 204 No Content
            return NoContent();
        }
    }
}
