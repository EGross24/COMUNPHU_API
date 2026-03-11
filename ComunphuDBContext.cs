using Microsoft.EntityFrameworkCore;
using COMUNPHU_API.Models;

namespace COMUNPHU_API
{
    public class ComunphuDBContext : DbContext
    {
        public ComunphuDBContext(DbContextOptions<ComunphuDBContext> options)
            : base(options)
        {
        }
        public DbSet<Facultad> Facultad { get; set; }
        public DbSet<Docente> Docente { get; set; }
        public DbSet<Comentario> Comentario { get; set; }
        public DbSet<Calificacion> Calificacion { get; set; }
    }
}
