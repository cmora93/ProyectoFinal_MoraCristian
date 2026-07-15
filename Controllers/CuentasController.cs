using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ProyectoFinal_MoraCristian.Data;
using ProyectoFinal_MoraCristian.Models;

namespace ProyectoFinal_MoraCristian.Controllers
{
    public class CuentasController : Controller
    {
        private readonly UserManager<UsuarioApplication> _userManager;
        private readonly SignInManager<UsuarioApplication> _signInManager;
        private readonly ApplicationDbContext _context;

        public CuentasController(
            UserManager<UsuarioApplication> userManager,
            SignInManager<UsuarioApplication> signInManager,
            ApplicationDbContext context)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _context = context;
        }
        

        // GET: Cuentas/Registrar
        public IActionResult Registrar()
        {
            // Carga las carreras desde la Base de Datos para el desplegable del prototipo
            ViewBag.Carreras = new SelectList(_context.Carreras.Where(c => c.Estado == "Activa"), "Codigo", "NombreCarrera");
            return View();
        }

        // POST: Cuentas/Registrar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Registrar(RegistroViewModel model)
        {
            if (ModelState.IsValid)
            {
                var usuario = new UsuarioApplication
                {
                    UserName = model.Email,
                    Email = model.Email,
                    NombreCompleto = model.NombreCompleto,
                    Identificacion = model.Identificacion,
                    PhoneNumber = model.Telefono,
                    Telefono = model.Telefono,
                    CarreraCodigo = model.CarreraCodigo
                };

                // Intenta registrar el usuario usando ASP.NET Identity
                //asignacion del rol
                var resultado = await _userManager.CreateAsync(usuario, model.Password);

                if (resultado.Succeeded)
                {
                    // Asigna automáticamente el rol de Estudiante al usuario recién creado
                    await _userManager.AddToRoleAsync(usuario, "Estudiante");

                    await _signInManager.SignInAsync(usuario, isPersistent: false);
                    return RedirectToAction("Perfil", "Estudiantes");
                }

                // Si hay errores de Identity (ej: contraseña muy corta), los añade al modelo
                foreach (var error in resultado.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            // Si falla el modelo, recarga las carreras para que no se caiga la vista
            ViewBag.Carreras = new SelectList(_context.Carreras.Where(c => c.Estado == "Activa"), "Codigo", "NombreCarrera");
            return View(model);
        }

        // GET: Cuentas/RegistrarAdmin
        public IActionResult RegistrarAdmin()
        {
            return View();
        }

        // POST: Cuentas/RegistrarAdmin
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegistrarAdmin(RegistroViewModel model)
        {
            // Nota: Removemos la validación de CarreraCodigo porque el administrador no la usa
            ModelState.Remove("CarreraCodigo");

            if (ModelState.IsValid)
            {
                var usuario = new UsuarioApplication
                {
                    UserName = model.Email,
                    Email = model.Email,
                    NombreCompleto = model.NombreCompleto,
                    Identificacion = model.Identificacion,
                    PhoneNumber = model.Telefono,
                    Telefono = model.Telefono
                    // Se deja CarreraCodigo en nulo o vacío ya que es un Administrador
                };

                // Registrar el usuario en ASP.NET Identity
                var resultado = await _userManager.CreateAsync(usuario, model.Password);

                if (resultado.Succeeded)
                {
                    // ¡AQUÍ ASIGNAMOS EL ROL DE ADMINISTRADOR!
                    await _userManager.AddToRoleAsync(usuario, "Administrador");

                    // Iniciamos sesión y mandamos al panel de control de Carreras
                    await _signInManager.SignInAsync(usuario, isPersistent: false);
                    return RedirectToAction("Index", "Carreras");
                }

                foreach (var error in resultado.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            return View(model);
        }

        // POST: Cuentas/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                // 1. Buscamos primero al usuario por su correo electrónico
                var usuario = await _userManager.FindByEmailAsync(model.Email);

                if (usuario != null)
                {
                    // 2. Intentamos iniciar sesión usando su UserName real de la base de datos
                    var resultado = await _signInManager.PasswordSignInAsync(usuario.UserName, model.Password, model.RememberMe, lockoutOnFailure: false);

                    // 3. Ahora sí evaluamos si el inicio de sesión fue exitoso
                    if (resultado.Succeeded)
                    {
                        // Obtiene los roles asignados al usuario autenticado
                        var roles = await _userManager.GetRolesAsync(usuario);

                        if (roles.Contains("Administrador"))
                        {
                            // Si es Admin, va directo a la gestión de carreras
                            return RedirectToAction("Index", "Carreras");
                        }
                        else
                        {
                            // Si es Estudiante, va a su perfil interno
                            return RedirectToAction("Perfil", "Estudiantes");
                        }
                    }
                }

                // Si el usuario no existe o la contraseña falló, añade el error para la vista
                ModelState.AddModelError(string.Empty, "Correo o contraseña no válidos.");
            }

            // Si el modelo falla, vuelve a cargar la vista del Index del Home pasando el modelo de login
            return View("~/Views/Home/Index.cshtml", model);
        }

        // GET: Cuentas/LogOut
        [Authorize]
        public async Task<IActionResult> LogOut()
        {
            // 1. Destruye la cookie de autenticación del usuario actual
            await _signInManager.SignOutAsync();

            // 2. Redirige limpiamente a la pantalla principal (Home/Index)
            return RedirectToAction("Index", "Home");
        }
    }
}