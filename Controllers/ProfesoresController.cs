using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoFinal_MoraCristian.Data;
using ProyectoFinal_MoraCristian.Models;

namespace ProyectoFinal_MoraCristian.Controllers
{
    [Authorize(Roles = "Administrador")] // Seguridad requerida
    public class ProfesoresController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProfesoresController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Profesores
        public async Task<IActionResult> Index()
        {
            return View(await _context.Profesores.ToListAsync());
        }

        // GET: Profesores/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Profesores/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Identificacion,NombreCompleto,Correo,Especialidad")] Profesor profesor)
        {
            if (ModelState.IsValid)
            {
                // Verificar que no exista otro profesor con la misma identificación
                if (ProfesorExists(profesor.Identificacion))
                {
                    ModelState.AddModelError("Identificacion", "Ya existe un profesor registrado con esta identificación.");
                    return View(profesor);
                }

                _context.Add(profesor);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(profesor);
        }

        // GET: Profesores/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null) return NotFound();

            var profesor = await _context.Profesores.FindAsync(id);
            if (profesor == null) return NotFound();

            return View(profesor);
        }

        // POST: Profesores/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("Identificacion,NombreCompleto,Correo,Especialidad")] Profesor profesor)
        {
            if (id != profesor.Identificacion) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(profesor);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProfesorExists(profesor.Identificacion)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(profesor);
        }

        // GET: Profesores/Delete/5
        public async Task<IActionResult> Delete(string id)
        {
            if (id == null) return NotFound();

            var profesor = await _context.Profesores.FirstOrDefaultAsync(m => m.Identificacion == id);
            if (profesor == null) return NotFound();

            return View(profesor);
        }

        // POST: Profesores/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var profesor = await _context.Profesores.FindAsync(id);
            if (profesor != null)
            {
                _context.Profesores.Remove(profesor);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool ProfesorExists(string id)
        {
            return _context.Profesores.Any(e => e.Identificacion == id);
        }
    }
}