using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using COMUNPHU_API.Models;

namespace COMUNPHU_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DocenteController : ControllerBase
    {
        private readonly ComunphuDBContext _context;

        public DocenteController(ComunphuDBContext context)
        {
            _context = context;
        }

        // GET: api/docente
        [HttpGet]
        public async Task<ActionResult> GetDocentes()
        {
            var docentes = await _context.Docente
                .Include(d => d.Facultad)
                .Include(d => d.Calificaciones)
                .Select(d => new
                {
                    d.Id,
                    d.Nombre,
                    d.Apellido,
                    d.Titulo,
                    d.Area,
                    Facultad = d.Facultad.Nombre,

                    Promedio = d.Calificaciones.Any()
                        ? d.Calificaciones.Average(c => c.Estrellas)
                        : 0
                })
                .ToListAsync();

            return Ok(docentes);
        }

        // GET: api/docente/1
        [HttpGet("{id}")]
        public async Task<ActionResult<Docente>> GetDocente(int id)
        {
            var docente = await _context.Docente
                .Include(d => d.Facultad)
                .Include(d => d.Comentarios)
                .Include(d => d.Calificaciones)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (docente == null)
            {
                return NotFound();
            }

            return docente;
        }
    }
}
