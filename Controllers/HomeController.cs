using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ProyectoFinal_MoraCristian.Models;

namespace ProyectoFinal_MoraCristian.Controllers
{
    public class HomeController : Controller
    {
        private readonly SignInManager<UsuarioApplication> _signInManager;
        private readonly UserManager<UsuarioApplication> _userManager;

        // Inyectamos los servicios de Identity en el constructor si no los tenías
        public HomeController(SignInManager<UsuarioApplication> signInManager, UserManager<UsuarioApplication> userManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            // 1. SI EL USUARIO YA TIENE UNA SESIÓN ACTIVA...
            if (_signInManager.IsSignedIn(User))
            {
                var usuario = await _userManager.GetUserAsync(User);
                if (usuario != null)
                {
                    var roles = await _userManager.GetRolesAsync(usuario);

                    // Lo mandamos a su pantalla correspondiente según su rol
                    if (roles.Contains("Administrador"))
                    {
                        return RedirectToAction("Index", "Carreras");
                    }
                    else
                    {
                        return RedirectToAction("Perfil", "Estudiantes");
                    }
                }
            }

            // 2. SI NO HAY SESIÓN ACTIVA, entonces sí le mostramos el formulario de login limpio
            return View(new LoginViewModel());
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}