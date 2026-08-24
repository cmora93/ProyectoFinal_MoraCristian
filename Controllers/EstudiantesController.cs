using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoFinal_MoraCristian.Data;
using ProyectoFinal_MoraCristian.Models;

namespace ProyectoFinal_MoraCristian.Controllers
{
    [Authorize(Roles = "Estudiante")]
    public class EstudiantesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<UsuarioApplication> _userManager;

        public EstudiantesController(ApplicationDbContext context, UserManager<UsuarioApplication> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Estudiantes/Perfil
        public async Task<IActionResult> Perfil()
        {
            // 1. Obtenemos al estudiante actual
            var estudiante = await _userManager.GetUserAsync(User);
            if (estudiante == null) return RedirectToAction("Index", "Home");

            // 2. Cargamos el nombre de su carrera
            if (!string.IsNullOrEmpty(estudiante.CarreraCodigo))
            {
                estudiante.Carrera = await _context.Carreras.FindAsync(estudiante.CarreraCodigo);
            }

            // 3. Buscamos todas sus matrículas, incluyendo los datos del curso y del profesor
            var misMatriculas = await _context.Matriculas
                .Include(m => m.Curso)
                .ThenInclude(c => c.Profesor)
                .Where(m => m.UsuarioId == estudiante.Id)
                .OrderByDescending(m => m.FechaMatricula)
                .ToListAsync();

            // Pasamos las matrículas a la vista usando ViewBag
            ViewBag.MisMatriculas = misMatriculas;

            return View(estudiante);
        }
    }
}