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

        // ---------------------------------------------------
        // RELACIÓN 1: ASOCIACIÓN CON LA CARRERA (Correcta)
        // ---------------------------------------------------
        [Required]
        [Display(Name = "Carrera")]
        public string CarreraCodigo { get; set; }

        [ForeignKey("CarreraCodigo")]
        public Carrera? Carrera { get; set; }

        // ---------------------------------------------------
        // RELACIÓN 2: ASOCIACIÓN CON EL PROFESOR (Faltante)
        // ---------------------------------------------------
        [Display(Name = "Profesor Asignado")]
        public string? ProfesorCodigo { get; set; } // O int, dependiendo de cómo hagas la llave del Profesor

        [ForeignKey("ProfesorCodigo")]
        public Profesor? Profesor { get; set; }

        // ---------------------------------------------------
        // RELACIÓN 3: ASOCIACIÓN CON MATRÍCULAS (Faltante)
        // ---------------------------------------------------
        public ICollection<Matricula>? Matriculas { get; set; }
    }
}