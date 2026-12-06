using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace GestionCursosApi.Models
{
    public class Curso
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ingrese el nombre del curso.")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingrese el nombre del docente.")]
        public string Docente { get; set; } = string.Empty;

        [JsonRequired]
        public bool Activo { get; set; }
    }
}
