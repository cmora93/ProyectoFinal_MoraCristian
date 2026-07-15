using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProyectoFinal_MoraCristian.Data;
using ProyectoFinal_MoraCristian.Models;

namespace ProyectoFinal_MoraCristian.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class CursosController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CursosController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Cursos
        // Todo: Revisión de flujo de matrícula para el avance final
        public async Task<IActionResult> Index()
        {
            // Trae los cursos cargando la información de la Carrera amarrada
            var cursos = await _context.Cursos.Include(c => c.Carrera).ToListAsync();
            return View(cursos);
        }

        // GET: Cursos/Create
        public IActionResult Create()
        {
            ViewBag.Carreras = new SelectList(_context.Carreras.Where(c => c.Estado == "Activa"), "Codigo", "NombreCarrera");
            return View();
        }

        // POST: Cursos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Curso curso)
        {
            if (ModelState.IsValid)
            {
                _context.Add(curso);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Carreras = new SelectList(_context.Carreras.Where(c => c.Estado == "Activa"), "Codigo", "NombreCarrera");
            return View(curso);
        }
    }
}