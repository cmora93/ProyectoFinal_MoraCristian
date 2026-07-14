using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ProyectoFinal_MoraCristian.Models;
using System.Collections.Generic;

namespace ProyectoFinal_MoraCristian.Data
{
    // Reemplazamos IdentityDbContext por IdentityDbContext<UsuarioApplication>
    public class ApplicationDbContext : IdentityDbContext<UsuarioApplication>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Definición de tus tablas principales para Entity Framework
        public DbSet<Carrera> Carreras { get; set; }
        public DbSet<Curso> Cursos { get; set; }

        // Nota: Las tablas de matrículas y reportes las configuraremos en el Avance 3,
        // pero las bases estructurales quedan listas aquí.
    }
}