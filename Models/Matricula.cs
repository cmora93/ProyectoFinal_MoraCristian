using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoFinal_MoraCristian.Models
{
    public class Matricula
    {
        [Key]
        public int Id { get; set; }

        public DateTime FechaMatricula { get; set; } = DateTime.Now;

        // Relación con el Estudiante (UsuarioApplication)
        [Required]
        public string UsuarioId { get; set; }

        [ForeignKey("UsuarioId")]
        public UsuarioApplication? Estudiante { get; set; }

        // Relación con el Curso
        [Required]
        public string CursoCodigo { get; set; }

        [ForeignKey("CursoCodigo")]
        public Curso? Curso { get; set; }
    }
}