using ProyectoFinal_ChavesCamposAndres.Data;
using ProyectoFinal_ChavesCamposAndres.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ProyectoFinal_ChavesCamposAndres.Controllers;
[Authorize(Roles = "Docente")]
public class DocenteController : Controller
{
    private readonly AplicacionDbContext _db;
    private readonly UserManager<Usuario> _usuarios;
    public DocenteController(
        AplicacionDbContext db,
        UserManager<Usuario> usuarios)
    {
        _db = db;
        _usuarios = usuarios;
    }
    public async Task<IActionResult> Index()
    {
        var usuarioId = _usuarios.GetUserId(User);
        var docente = await _db.Docentes.AsNoTracking()
            .Include(x => x.Carrera)
            .FirstOrDefaultAsync(x => x.UsuarioId == usuarioId);
        if (docente is null) return NotFound();
        ViewBag.Carrera = docente.Carrera?.Nombre ?? "Sin asignar";
        return View(await _db.Cursos.AsNoTracking()
            .Include(x => x.Carrera)
            .Where(x => x.DocenteId == docente.Id)
            .OrderBy(x => x.Codigo)
            .ToListAsync());
    }
    public async Task<IActionResult> Estudiantes(int id)
    {
        var usuarioId = _usuarios.GetUserId(User);
        var curso = await _db.Cursos.AsNoTracking()
            .Include(x => x.Docente)
            .FirstOrDefaultAsync(x =>
                x.Id == id &&
                x.Docente != null &&
                x.Docente.UsuarioId == usuarioId);
        if (curso is null) return NotFound();
        ViewBag.Curso = curso.Codigo + " — " + curso.Nombre;
        return View(await _db.Matriculas.AsNoTracking()
            .Include(x => x.Estudiante)
            .ThenInclude(x => x!.Usuario)
            .Where(x => x.CursoId == id)
            .OrderBy(x => x.Estudiante!.Usuario!.NombreCompleto)
            .ToListAsync());
    }
}