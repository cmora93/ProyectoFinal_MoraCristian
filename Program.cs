using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ProyectoFinal_MoraCristian.Data;
using ProyectoFinal_MoraCristian.Models;

var builder = WebApplication.CreateBuilder(builder => { });

// ... Configuración de la conexión a la Base de Datos (SQL Server) ...

// MODIFICAR ESTA SECCIÓN: Agregar soporte para Roles y usar UsuarioApplication
builder.Services.AddIdentity<UsuarioApplication, IdentityRole>(options => {
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequireDigit = false;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages(); // Requerido por las vistas Scaffolded de Identity

var app = builder.Build();

// ... Resto del middleware del ciclo de vida de la app (Authentication, Authorization) ...
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();

app.Run();
