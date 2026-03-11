using Microsoft.AspNetCore.Mvc;
using COMUNPHU_API.Models;
using Microsoft.EntityFrameworkCore;

namespace COMUNPHU_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ComentarioController : ControllerBase
    {
        private readonly ComunphuDBContext _context;

        public ComentarioController(ComunphuDBContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Comentario>>> GetComentarios()
        {
            var comentarios = await _context.Comentario
                .OrderByDescending(c => c.Fecha)
                .ToListAsync();

            return Ok(comentarios);
        }

        // POST: api/comentario
        [HttpPost]
        public async Task<ActionResult<Comentario>> PostComentario(Comentario comentario)
        {
            comentario.Fecha = DateTime.Now;   // 👈 agregar esto

            _context.Comentario.Add(comentario);
            await _context.SaveChangesAsync();

            return Ok(comentario);
        }
    }
}
