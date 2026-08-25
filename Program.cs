using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ProyectoFinal_MoraCristian.Data;
using ProyectoFinal_MoraCristian.Models;

var builder = WebApplication.CreateBuilder(args);

// Configuración de la Conexión a la Base de Datos
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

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


builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Home/Index";        // Destino si el usuario no está autenticado
    options.AccessDeniedPath = "/Home/Index"; // Destino si no tiene el rol (ej: Admin entrando a Matrícula)
});

builder.Services.AddControllersWithViews();

// --- CORRECCIÓN DE SWAGGER AQUÍ ---
builder.Services.AddEndpointsApiExplorer(); // <- LÍNEA AGREGADA: Necesaria para que Swagger detecte las APIs
builder.Services.AddSwaggerGen();           // Habilita la generación de Swagger
// ----------------------------------

builder.Services.AddRazorPages(); // Requerido por las vistas Scaffolded de Identity

var app = builder.Build();


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

// 1. PRIMERO SIEMPRE VA EL ENRUTAMIENTO
app.UseRouting();

// Activa el middleware de Swagger
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "API Sistema de Matrícula V1");
});

// 2. LUEGO VA LA SEGURIDAD (En este orden estricto)
app.UseAuthentication();
app.UseAuthorization();

// 3. SE MAPEAN LAS RUTAS
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();

// 4. CREACIÓN DE ROLES (Justo antes del Run)
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

    // Crear el rol de Administrador si no existe
    if (!await roleManager.RoleExistsAsync("Administrador"))
    {
        await roleManager.CreateAsync(new IdentityRole("Administrador"));
    }

    // Crear el rol de Estudiante si no existe
    if (!await roleManager.RoleExistsAsync("Estudiante"))
    {
        await roleManager.CreateAsync(new IdentityRole("Estudiante"));
    }
}

// 5. SE ARRANCA LA APLICACIÓN
app.Run();