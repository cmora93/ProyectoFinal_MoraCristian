using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoFinal_MoraCristian.Models
{
    public class UsuarioApplication : IdentityUser
    {
        [Required]
        [Display(Name = "Nombre completo")]
        public string NombreCompleto { get; set; }

        [Required]
        [Display(Name = "Identificación")]
        public string Identificacion { get; set; }

        [Required]
        public string Telefono { get; set; }

        // Relación: El estudiante pertenece a una carrera
        [Display(Name = "Selección Carrera")]
        public string? CarreraCodigo { get; set; }

        [ForeignKey("CarreraCodigo")]
        public Carrera? Carrera { get; set; }
    }
}