using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ProyectoFinal_MoraCristian.Models;

namespace ProyectoFinal_MoraCristian.Data
{
    public class ApplicationDbContext : IdentityDbContext<UsuarioApplication>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Tablas requeridas por el manual
        public DbSet<Carrera> Carreras { get; set; }
        public DbSet<Curso> Cursos { get; set; }
        public DbSet<Profesor> Profesores { get; set; }
        public DbSet<Matricula> Matriculas { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            // ¡Crucial para que Identity funcione correctamente!
            base.OnModelCreating(builder);

            // Aquí puedes agregar configuraciones adicionales (Fluent API)
            // Por ejemplo, si tu tabla Matricula tiene llaves compuestas:
            // builder.Entity<Matricula>().HasKey(m => new { m.UsuarioId, m.CursoId });
        }
    }
}