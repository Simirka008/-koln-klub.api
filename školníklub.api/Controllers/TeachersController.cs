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

            [HttpGet]
            public async Task<ActionResult<IEnumerable<TeacherResponDto>>> GetAll()
            {
                
                IEnumerable<TeacherResponDto> teachers = await _service.GetAllAsync();
                return Ok(teachers);
            }

            [HttpGet("{id}")]
            public async Task<ActionResult<TeacherResponDto>> GetById(int id)
            {
                TeacherResponDto? teacher = await _service.GetByIdAsync(id);
                if (teacher is null)
                    return NotFound();

                return Ok(teacher);
            }

            [HttpPost]
            public async Task<ActionResult<TeacherResponDto>> Create(CreateTeacherDtos dto)
            {
                try
                {
                    TeacherResponDto created = await _service.CreateAsync(dto);

                    return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
                }
                catch (ArgumentException ex)
                {
                    return BadRequest(ex.Message);
                }
            }

            [HttpPut("{id}")]
            public async Task<ActionResult<TeacherResponDto>> Update(int id, UpdateTeacherDtos dto)
            {
                try
                {
                    TeacherResponDto? updated = await _service.UpdateAsync(id, dto);
                    if (updated is null)
                        return NotFound();

                    return Ok(updated);
                }
                catch (ArgumentException ex)
                {
                    return BadRequest(ex.Message);
                }
            }

            [HttpDelete("{id}")]
            public async Task<IActionResult> Delete(int id)
            {
                bool deleted = await _service.DeleteAsync(id);
                if (!deleted)
                    return NotFound();

                return NoContent();
            }
        }