using System.ComponentModel.DataAnnotations;

namespace ProyectoFinal_MoraCristian.Models
{
    public class Profesor
    {
        [Key]
        [StringLength(20)]
        [Display(Name = "Identificación")]
        public string Identificacion { get; set; }

        [Required]
        [Display(Name = "Nombre Completo")]
        public string NombreCompleto { get; set; }

        [Required]
        [EmailAddress]
        public string Correo { get; set; }

        [Required]
        public string Especialidad { get; set; }

        // Relación: Un profesor puede impartir muchos cursos
        public ICollection<Curso>? Cursos { get; set; }
    }
}