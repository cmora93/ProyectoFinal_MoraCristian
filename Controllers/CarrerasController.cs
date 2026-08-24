using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoFinal_MoraCristian.Data;
using ProyectoFinal_MoraCristian.Models;
using System.Linq;

namespace ProyectoFinal_MoraCristian.Controllers
{
    public class CarrerasController : Controller
    {
        private readonly ApplicationDbContext _context;

        // Inyección de dependencias para usar la base de datos
        public CarrerasController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. LISTAR CARRERAS
        public async Task<IActionResult> Index()
        {
            var carreras = await _context.Carreras.ToListAsync();
            return View(carreras);
        }

        // 2. VISTA PARA CREAR CARRERA (Solo Admin)
        [Authorize(Roles = "Administrador")]
        public IActionResult Crear()
        {
            return View();
        }

        // 3. PROCESAR LA CREACIÓN DE LA CARRERA (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador")] // OBLIGA A QUE SEA ADMIN
        public IActionResult Crear(Carrera nuevaCarrera)
        {
            if (ModelState.IsValid)
            {
                _context.Carreras.Add(nuevaCarrera);
                _context.SaveChanges(); // Guarda físicamente en SQL
                return RedirectToAction(nameof(Index));
            }
            return View(nuevaCarrera);
        }

        // =================================================================
        // 4. VISTA PARA EDITAR CARRERA (GET: Carreras/Edit/01)
        // =================================================================
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // Buscamos la carrera por su código para rellenar el formulario
            var carrera = await _context.Carreras.FindAsync(id);
            if (carrera == null)
            {
                return NotFound();
            }
            return View(carrera);
        }

        // =================================================================
        // 5. PROCESAR LA EDICIÓN DE LA CARRERA (POST: Carreras/Edit/01)
        // =================================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Edit(string id, Carrera carrera)
        {
            if (id != carrera.Codigo)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(carrera);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Carreras.Any(e => e.Codigo == carrera.Codigo))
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
            return View(carrera);
        }

        // =================================================================
        // 6. NUEVO: MÉTODO GET PARA MOSTRAR LA CONFIRMACIÓN DE ELIMINACIÓN
        // =================================================================
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // Buscamos la carrera por su código para mostrársela al administrador
            var carrera = await _context.Carreras
                .FirstOrDefaultAsync(m => m.Codigo == id);

            if (carrera == null)
            {
                return NotFound();
            }

            return View(carrera);
        }

        // 7. PROCESAR LA ELIMINACIÓN DE LA CARRERA (POST)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var carrera = await _context.Carreras.FindAsync(id);
            if (carrera == null)
            {
                return NotFound();
            }

            // 1. VALIDACIÓN: Verificar si algún estudiante ya tiene registrada esta carrera
            bool tieneEstudiantes = await _context.Users.AnyAsync(u => u.CarreraCodigo == id);

            if (tieneEstudiantes)
            {
                // Si hay alumnos amarrados, guardamos un mensaje de error en el TempData
                TempData["MensajeError"] = "No se puede eliminar la carrera '" + carrera.NombreCarrera + "' porque ya existen estudiantes matriculados en ella.";

                // Redirigimos al Index para que no se procese el borrado
                return RedirectToAction(nameof(Index));
            }

            // 2. SI PASA LA VALIDACIÓN: Procedemos a borrar de forma segura
            _context.Carreras.Remove(carrera);
            await _context.SaveChangesAsync();

            TempData["MensajeExito"] = "La carrera '" + carrera.NombreCarrera + "' se eliminó correctamente.";
            return RedirectToAction(nameof(Index));
        }
    }
}