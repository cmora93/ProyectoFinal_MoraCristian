using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoFinal_MoraCristian.Models
{
    public class Curso
    {
        [Key]
        [Display(Name = "Código")]
        public string Codigo { get; set; } // Ejemplo: SIS-101

        [Required]
        [Display(Name = "Curso")]
        public string NombreCurso { get; set; } // Ejemplo: Introducción a la programación

        [Required]
        public string Horario { get; set; } // Ejemplo: Lunes 6:00 p. m.

        [Required]
        public int Creditos { get; set; } // Ejemplo: 4

        [Required]
        public string Cupo { get; set; } = "Disponible"; // Disponible / Lleno

        // Clave foránea para asociar el curso a una carrera
        [Required]
        [Display(Name = "Carrera")]
        public string CarreraCodigo { get; set; }

        [ForeignKey("CarreraCodigo")]
        public Carrera? Carrera { get; set; }
    }
}   