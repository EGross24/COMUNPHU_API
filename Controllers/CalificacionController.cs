using Microsoft.AspNetCore.Mvc;
using COMUNPHU_API.Models;

namespace COMUNPHU_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CalificacionController : ControllerBase
    {
        private readonly ComunphuDBContext _context;

        public CalificacionController(ComunphuDBContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<ActionResult> PostCalificacion(Calificacion calificacion)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _context.Calificacion.Add(calificacion);
            await _context.SaveChangesAsync();

            return Ok(calificacion);
        }
    }
}