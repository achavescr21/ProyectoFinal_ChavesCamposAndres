using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoFinal_ChavesCamposAndres.Data;
using ProyectoFinal_ChavesCamposAndres.ViewModels;

namespace ProyectoFinal_ChavesCamposAndres.Controllers;
[Authorize]
public class InicioController : Controller
{
    private readonly AplicacionDbContext _db;

    public InicioController(AplicacionDbContext db) => _db = db;
    public async Task<IActionResult> Index()
    {
        if (User.IsInRole("Administrador"))
        {
            var modelo = new ResumenVM
            {
                Estudiantes = await _db.Estudiantes.CountAsync(),
                Carreras = await _db.Carreras.CountAsync(),
                Cursos = await _db.Cursos.CountAsync(),
                Docentes = await _db.Docentes.CountAsync(),
                Matriculas = await _db.Matriculas.CountAsync()
            };
            return View("Administrador", modelo);
        }
        if (User.IsInRole("Docente"))
            return RedirectToAction("Index", "Docente");
        return RedirectToAction("Index", "Estudiante");
    }
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Resumen()
    {
        var datos = await _db.Cursos.AsNoTracking()
            .Select(x => new
            {
                x.Codigo,
                Cantidad = _db.Matriculas.Count(m => m.CursoId == x.Id)
            })
            .OrderByDescending(x => x.Cantidad)
            .ThenBy(x => x.Codigo)
            .Take(10)
            .ToListAsync();
        return Json(datos);
    }
    [AllowAnonymous]
    public IActionResult Error() => View();
}