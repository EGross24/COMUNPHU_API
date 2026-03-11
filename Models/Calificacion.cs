using COMUNPHU_API.Models;
using System.Text.Json.Serialization;

public class Calificacion
{
    public int Id { get; set; }

    public int DocenteId { get; set; }

    [JsonIgnore]
    public Docente? Docente { get; set; }

    public int Estrellas { get; set; }
}
