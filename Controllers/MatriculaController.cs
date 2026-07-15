using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoFinal_MoraCristian.Data;
using ProyectoFinal_MoraCristian.Models;

namespace ProyectoFinal_MoraCristian.Controllers
{
    [Authorize(Roles = "Estudiante")]
    public class MatriculaController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<UsuarioApplication> _userManager;

        // Inyectamos el UserManager para obtener los datos del usuario firmado
        public MatriculaController(ApplicationDbContext context, UserManager<UsuarioApplication> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Matricula/SeleccionarCursos
        public async Task<IActionResult> SeleccionarCursos()
        {
            // 1. Obtenemos el usuario estudiante que tiene la sesión activa
            var estudiante = await _userManager.GetUserAsync(User);

            if (estudiante == null || string.IsNullOrEmpty(estudiante.CarreraCodigo))
            {
                return RedirectToAction("Index", "Home");
            }

            // 2. Buscamos la carrera asignada al estudiante
            var carrera = await _context.Carreras.FindAsync(estudiante.CarreraCodigo);
            if (carrera == null)
            {
                return NotFound();
            }

            // 3. Filtramos los cursos pertenecientes a SU carrera
            var cursosDisponibles = await _context.Cursos
                .Where(c => c.CarreraCodigo == estudiante.CarreraCodigo && c.Cupo == "Disponible")
                .Include(c => c.Carrera)
                .ToListAsync();

            ViewBag.NombreCarrera = carrera.NombreCarrera;
            ViewBag.CarreraCodigo = estudiante.CarreraCodigo;

            return View(cursosDisponibles);
        }
    }
}