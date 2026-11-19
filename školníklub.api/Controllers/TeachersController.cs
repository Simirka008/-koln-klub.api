using Microsoft.AspNetCore.Mvc;
using školníklub.api.Entities;

namespace školníklub.api.Controllers
{
    [ApiController]
    [Route("api/teachers")]
    public class TeachersController:ControllerBase
    {
        private static readonly List<Teacher> teachers = new()
    {
        new Teacher{Id = 1, FirstName = "Jan", LastName = "Novák", Email = "jan.novak@skola.cz"},
        new Teacher{Id = 2,FirstName = "Petra",LastName = "Svobodová",Email = "petra.svobodova@skola.cz"},
        new Teacher{Id = 3,FirstName = "Martin",LastName = "Dvořák",Email = null}
    };
        [HttpGet]
        public ActionResult<List<Teacher>> GetAll()
        {
            return Ok(teachers);
        }

        public ActionResult<Teacher> getbyid(int id)
        {
            foreach (var a in teachers)
            {
                if (a.Id == id)

                {
                    return Ok(a);
                }

            }

            return NotFound(); //404
        }
    }
}
