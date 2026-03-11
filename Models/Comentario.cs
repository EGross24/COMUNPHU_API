using System.Text.Json.Serialization;

namespace COMUNPHU_API.Models
{
    public class Comentario
    {
        public int Id { get; set; }

        public int DocenteId { get; set; }

        [JsonIgnore]
        public Docente? Docente { get; set; }

        public string Texto { get; set; }

        public DateTime? Fecha { get; set; }
    }
}