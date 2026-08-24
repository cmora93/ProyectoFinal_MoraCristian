using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoFinal_MoraCristian.Data;

namespace ProyectoFinal_MoraCristian.Controllers
{
    [Authorize(Roles = "Administrador")] // Solo administradores pueden ver los reportes
    public class ReportesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReportesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Reportes/Matriculas
        public async Task<IActionResult> Matriculas()
        {
            // Consultamos todas las matrículas, incluyendo los datos del estudiante, curso y carrera
            var todasLasMatriculas = await _context.Matriculas
                .Include(m => m.Estudiante)
                .Include(m => m.Curso)
                    .ThenInclude(c => c.Carrera) // Incluimos la carrera que está dentro del curso
                .OrderByDescending(m => m.FechaMatricula)
                .ToListAsync();

            return View(todasLasMatriculas);
        }
    }
}