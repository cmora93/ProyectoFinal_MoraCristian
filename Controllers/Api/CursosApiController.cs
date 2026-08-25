using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoFinal_MoraCristian.Data;

namespace ProyectoFinal_MoraCristian.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class CursosApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CursosApiController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/CursosApi
        // Este endpoint será documentado y probado por Swagger
        [HttpGet]
        public async Task<IActionResult> GetCursosPublicos()
        {
            var cursos = await _context.Cursos
                .Select(c => new
                {
                    c.Codigo,
                    c.NombreCurso,
                    c.Creditos,
                    c.Horario
                })
                .ToListAsync();

            return Ok(cursos);
        }
    }
}