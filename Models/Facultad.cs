using System.Collections.Generic;

namespace COMUNPHU_API.Models
{
    public class Facultad
    {
        public int Id { get; set; }
        public string Nombre { get; set; }

        public List<Docente> Docentes { get; set; }
    }
}