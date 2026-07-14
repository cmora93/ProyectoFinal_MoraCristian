using System.ComponentModel.DataAnnotations;

namespace ProyectoFinal_MoraCristian.Models
{
    public class Carrera
    {
        [Key]
        [Display(Name = "Código")]
        public string Codigo { get; set; } // Ejemplo: CAR-01

        [Required]
        [Display(Name = "Carrera")]
        public string NombreCarrera { get; set; } // Ejemplo: Ingeniería en Sistemas

        [Required]
        public string Estado { get; set; } = "Activa"; // Activa / Inactiva

        // Relación: Una carrera tiene muchos cursos
        public ICollection<Curso>? Cursos { get; set; }
    }
}