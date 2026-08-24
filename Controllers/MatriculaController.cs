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

        // --------------------------------------------------------
        // GET: Matricula/SeleccionarCursos
        public async Task<IActionResult> SeleccionarCursos()
        {
            var estudiante = await _userManager.GetUserAsync(User);
            if (estudiante == null || string.IsNullOrEmpty(estudiante.CarreraCodigo))
            {
                return RedirectToAction("Index", "Home");
            }

            var carrera = await _context.Carreras.FindAsync(estudiante.CarreraCodigo);
            if (carrera == null) return NotFound();

            var cursosDisponibles = await _context.Cursos
                .Where(c => c.CarreraCodigo == estudiante.CarreraCodigo && c.Cupo == "Disponible")
                .Include(c => c.Carrera)
                .ToListAsync();

            // NUEVO: Buscamos qué cursos ya tiene matriculados este estudiante
            var matriculados = await _context.Matriculas
                .Where(m => m.UsuarioId == estudiante.Id)
                .Select(m => m.CursoCodigo)
                .ToListAsync();

            ViewBag.NombreCarrera = carrera.NombreCarrera;
            ViewBag.CursosMatriculados = matriculados; // Lo enviamos a la vista

            return View(cursosDisponibles);
        }

        // --------------------------------------------------------
        // POST: Matricula/ConfirmarMatriculaCurso
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmarMatriculaCurso(string cursoCodigo)
        {
            var estudiante = await _userManager.GetUserAsync(User);
            if (estudiante == null)
            {
                return Json(new { success = false, message = "La sesión ha expirado. Por favor, inicia sesión nuevamente." });
            }

            // Validamos que el curso exista y tenga cupo
            var curso = await _context.Cursos
                .FirstOrDefaultAsync(c => c.Codigo == cursoCodigo && c.Cupo == "Disponible");

            if (curso == null)
            {
                return Json(new { success = false, message = "El curso no existe o ya no tiene cupo disponible." });
            }

            // Verificamos que el estudiante no esté ya matriculado en ese curso
            bool yaMatriculado = await _context.Matriculas
                .AnyAsync(m => m.UsuarioId == estudiante.Id && m.CursoCodigo == cursoCodigo);

            if (yaMatriculado)
            {
                return Json(new { success = false, message = "Ya te encuentras matriculado en este curso." });
            }

            // Creamos el registro en la base de datos
            var nuevaMatricula = new Matricula
            {
                UsuarioId = estudiante.Id,
                CursoCodigo = cursoCodigo,
                FechaMatricula = DateTime.Now
            };

            _context.Matriculas.Add(nuevaMatricula);
            await _context.SaveChangesAsync();

            // Respuesta exitosa para AJAX
            return Json(new { success = true, message = $"¡Te has matriculado exitosamente en {curso.NombreCurso}!" });
        }
    
    // POST: Matricula/QuitarMatriculaCurso (Llamada AJAX)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> QuitarMatriculaCurso(string cursoCodigo)
        {
            var estudiante = await _userManager.GetUserAsync(User);
            if (estudiante == null) return Json(new { success = false, message = "Sesión expirada." });

            var matricula = await _context.Matriculas
                .FirstOrDefaultAsync(m => m.UsuarioId == estudiante.Id && m.CursoCodigo == cursoCodigo);

            if (matricula != null)
            {
                _context.Matriculas.Remove(matricula);
                await _context.SaveChangesAsync();
                return Json(new { success = true, message = "El curso ha sido removido de tu matrícula." });
            }

            return Json(new { success = false, message = "No estabas matriculado en este curso." });
        }

        // GET: Matricula/Recibo
        [HttpGet]
        public async Task<IActionResult> Recibo()
        {
            var estudiante = await _userManager.GetUserAsync(User);
            if (estudiante == null) return RedirectToAction("Index", "Home");

            estudiante.Carrera = await _context.Carreras.FindAsync(estudiante.CarreraCodigo);

            // Cargamos los cursos que el estudiante logró matricular
            var misMatriculas = await _context.Matriculas
                .Include(m => m.Curso)
                .Where(m => m.UsuarioId == estudiante.Id)
                .ToListAsync();

            ViewBag.MisMatriculas = misMatriculas;
            return View(estudiante);
        }
    }
}