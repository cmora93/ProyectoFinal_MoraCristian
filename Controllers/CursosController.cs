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

        // -----------------------------------------------------------
        // GET: Cursos
        // -----------------------------------------------------------
        public async Task<IActionResult> Index(string searchString, int? creditosFilter, int? pageNumber)
        {
            // Guardamos los valores actuales para mantenerlos en los inputs de la vista
            ViewData["CurrentFilter"] = searchString;
            ViewData["CurrentCreditos"] = creditosFilter;

            // 1. Consulta base (aún no se ejecuta en la BD)
            var cursosQuery = _context.Cursos
                .Include(c => c.Carrera)
                .Include(c => c.Profesor)
                .AsQueryable();

            // 2. Aplicar Filtro por Búsqueda de Texto (Nombre o Código)
            if (!string.IsNullOrEmpty(searchString))
            {
                cursosQuery = cursosQuery.Where(c =>
                    c.NombreCurso.Contains(searchString) ||
                    c.Codigo.Contains(searchString));
            }

            // 3. Aplicar Filtro Específico por Créditos
            if (creditosFilter.HasValue)
            {
                cursosQuery = cursosQuery.Where(c => c.Creditos == creditosFilter.Value);
            }

            // 4. Lógica de Paginación
            int pageSize = 5; // Cantidad de registros por página
            int pageIndex = pageNumber ?? 1;
            int totalItems = await cursosQuery.CountAsync();

            // Calculamos el total de páginas
            int totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
            ViewData["TotalPages"] = totalPages;
            ViewData["PageIndex"] = pageIndex;

            // 5. Ejecutamos la consulta paginada
            var cursosPaginados = await cursosQuery
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return View(cursosPaginados);
        }

        // -----------------------------------------------------------
        // GET: Cursos/Create
        // -----------------------------------------------------------
        public IActionResult Create()
        {
            ViewBag.Carreras = new SelectList(_context.Carreras.Where(c => c.Estado == "Activa"), "Codigo", "NombreCarrera");

            // Agregamos el SelectList para los profesores en la creación
            ViewBag.ProfesorCodigo = new SelectList(_context.Profesores, "Identificacion", "NombreCompleto");

            return View();
        }

        // -----------------------------------------------------------
        // POST: Cursos/Create
        // -----------------------------------------------------------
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

            // Si falla, recargamos los ViewBag
            ViewBag.Carreras = new SelectList(_context.Carreras.Where(c => c.Estado == "Activa"), "Codigo", "NombreCarrera", curso.CarreraCodigo);
            ViewBag.ProfesorCodigo = new SelectList(_context.Profesores, "Identificacion", "NombreCompleto", curso.ProfesorCodigo);

            return View(curso);
        }

        // -----------------------------------------------------------
        // GET: Cursos/Edit/5
        // Muestra el formulario para editar un curso existente
        // -----------------------------------------------------------
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var curso = await _context.Cursos.FindAsync(id);
            if (curso == null)
            {
                return NotFound();
            }

            // Usamos ViewData o ViewBag (es lo mismo) para llenar los Dropdowns en la vista Edit
            ViewBag.CarreraCodigo = new SelectList(_context.Carreras.Where(c => c.Estado == "Activa"), "Codigo", "NombreCarrera", curso.CarreraCodigo);
            ViewBag.ProfesorCodigo = new SelectList(_context.Profesores, "Identificacion", "NombreCompleto", curso.ProfesorCodigo);

            return View(curso);
        }

        // -----------------------------------------------------------
        // POST: Cursos/Edit/5
        // Procesa los cambios cuando se envía el formulario
        // -----------------------------------------------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("Codigo,NombreCurso,Horario,Creditos,Cupo,CarreraCodigo,ProfesorCodigo")] Curso curso)
        {
            if (id != curso.Codigo)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(curso);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CursoExists(curso.Codigo))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }

            // Si el modelo no es válido, recargamos los Dropdowns y volvemos a mostrar la vista
            ViewBag.CarreraCodigo = new SelectList(_context.Carreras.Where(c => c.Estado == "Activa"), "Codigo", "NombreCarrera", curso.CarreraCodigo);
            ViewBag.ProfesorCodigo = new SelectList(_context.Profesores, "Identificacion", "NombreCompleto", curso.ProfesorCodigo);

            return View(curso);
        }

        // -----------------------------------------------------------
        // GET: Cursos/Delete/5
        // Muestra la vista de confirmación antes de eliminar
        // -----------------------------------------------------------
        public async Task<IActionResult> Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // Incluimos Carrera y Profesor para mostrar sus nombres en la vista de confirmación
            var curso = await _context.Cursos
                .Include(c => c.Carrera)
                .Include(c => c.Profesor)
                .FirstOrDefaultAsync(m => m.Codigo == id);

            if (curso == null)
            {
                return NotFound();
            }

            return View(curso);
        }

        // -----------------------------------------------------------
        // POST: Cursos/Delete/5
        // Ejecuta la eliminación real en la base de datos
        // -----------------------------------------------------------
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var curso = await _context.Cursos.FindAsync(id);
            if (curso != null)
            {
                _context.Cursos.Remove(curso);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // Método auxiliar para verificar si el curso existe
        private bool CursoExists(string id)
        {
            return _context.Cursos.Any(e => e.Codigo == id);
        }
    }
}