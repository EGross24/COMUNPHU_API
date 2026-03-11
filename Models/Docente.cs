using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace COMUNPHU_API.Models
{
    public class Docente
    {
        public int Id { get; set; }

        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Titulo { get; set; }
        public string Area { get; set; }

        public int FacultadId { get; set; }
        [JsonIgnore]
        public Facultad Facultad { get; set; }

        public List<Comentario> Comentarios { get; set; }
        public List<Calificacion> Calificaciones { get; set; }
    }
}