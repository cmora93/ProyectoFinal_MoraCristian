using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ProyectoFinal_MoraCristian.Models;

namespace ProyectoFinal_MoraCristian.Controllers
{
    [Authorize] // Bloquea el acceso a cualquiera que no esté logueado
    public class EstudiantesController : Controller
    {
        private readonly UserManager<UsuarioApplication> _userManager;

        public EstudiantesController(UserManager<UsuarioApplication> userManager)
        {
            _userManager = userManager;
        }

        // GET: Estudiantes/Perfil
        public async Task<IActionResult> Perfil()
        {
            // Obtiene al estudiante que tiene la sesión activa
            var estudiante = await _userManager.GetUserAsync(User);
            if (estudiante == null)
            {
                return RedirectToAction("Index", "Home");
            }

            return View(estudiante);
        }
    }
}
