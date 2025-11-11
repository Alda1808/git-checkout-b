using BibliotecaAPI.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class UsuariosController : ControllerBase
{
    private readonly AppDbContext _context;

    public UsuariosController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<object>>> GetUsuarios()
    {
        var usuarios = await _context.Usuarios
            .Include(u => u.Prestamos) // Trae los préstamos de cada usuario
            .Select(u => new
            {
                Nombre = u.Nombre,
                Codigo = u.Codigo,
                Email = u.Email,
                Telefono = u.Telefono,
                PrestamosActivos = u.Prestamos.Count(p => p.Estado == "activo"), // Contamos solo activos
                Estado = u.Estado
            })
            .ToListAsync();

        return Ok(usuarios);
    }
}