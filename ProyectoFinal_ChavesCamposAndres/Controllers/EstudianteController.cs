using System.Data;
using ProyectoFinal_ChavesCamposAndres.Data;
using ProyectoFinal_ChavesCamposAndres.Models;
using ProyectoFinal_ChavesCamposAndres.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ProyectoFinal_ChavesCamposAndres.Controllers;
[Authorize(Roles = "Estudiante")]
public class EstudianteController : Controller
{
    private readonly AplicacionDbContext _db;
    private readonly UserManager<Usuario> _usuarios;
    public EstudianteController(
        AplicacionDbContext db,
        UserManager<Usuario> usuarios)
    {
        _db = db;
        _usuarios = usuarios;
    }
    private Task<Estudiante?> CuentaActual() =>
        _db.Estudiantes.AsNoTracking()
            .Include(x => x.Usuario)
            .Include(x => x.Carrera)
            .FirstOrDefaultAsync(x =>
                x.UsuarioId == _usuarios.GetUserId(User));
    public async Task<IActionResult> Index()
    {
        var estudiante = await CuentaActual();

        return estudiante is null
            ? NotFound()
            : View(estudiante);
    }
    private async Task<CatalogoVM> Catalogo(
        Estudiante estudiante,
        int[] seleccion,
        string? busqueda = null,
        int? creditos = null,
        int pagina = 1)
    {
        busqueda = (busqueda ?? "").Trim();
        var matriculados = (await _db.Matriculas
            .Where(x => x.EstudianteId == estudiante.Id)
            .Select(x => x.CursoId)
            .ToListAsync())
            .ToHashSet();
        var consulta = _db.Cursos.AsNoTracking()
            .Include(x => x.Docente)
            .Where(x => x.CarreraId == estudiante.CarreraId);
        var elegidos = await consulta
            .Where(x =>
                seleccion.Contains(x.Id) &&
                !matriculados.Contains(x.Id))
            .ToListAsync();
        if (busqueda.Length > 0)
        {
            consulta = consulta.Where(x =>
                x.Codigo.Contains(busqueda) ||
                x.Nombre.Contains(busqueda));
        }
        if (creditos.HasValue)
            consulta = consulta.Where(x =>
                x.Creditos == creditos.Value);
        var listado = await PaginaVM<Curso>.CrearAsync(
            consulta.OrderBy(x => x.Codigo).ThenBy(x => x.Id),
            pagina);
        listado.Accion = nameof(Cursos);
        listado.Filtros = new()
        {
            ["busqueda"] = busqueda,
            ["creditos"] = creditos?.ToString() ?? "",
            ["seleccion"] = string.Join(
                ",",
                elegidos.Select(x => x.Id))
        };
        return new CatalogoVM
        {
            Estudiante = estudiante,
            Cursos = elegidos,
            Seleccionados = elegidos
                .Select(x => x.Id)
                .ToHashSet(),
            Matriculados = matriculados,
            Pagina = listado,
            Filtros = new FiltrosCursosVM
            {
                Controlador = "Estudiante",
                Accion = nameof(Cursos),
                Busqueda = busqueda,
                Creditos = creditos
            }
        };
    }
    public async Task<IActionResult> Cursos(
        string? seleccion,
        string? busqueda,
        int? creditos,
        int pagina = 1)
    {
        var estudiante = await CuentaActual();
        if (estudiante is null) return NotFound();
        var ids = (seleccion ?? "")
            .Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(x => int.TryParse(x, out var id) ? id : 0)
            .Where(x => x > 0)
            .Distinct()
            .ToArray();
        var modelo = await Catalogo(
            estudiante,
            ids,
            busqueda,
            creditos,
            pagina);
        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            return PartialView("_ListadoCatalogo", modelo);

        return View(modelo);
    }
    private async Task<MatriculaVM> ValidarSeleccion(
        Estudiante estudiante,
        int[] ids)
    {
        if (ids.Length == 0)
        {
            ModelState.AddModelError(
                "",
                "Selecciona al menos un curso.");
        }
        var cursos = await _db.Cursos.AsNoTracking()
            .Include(x => x.Docente)
            .Where(x =>
                ids.Contains(x.Id) &&
                x.CarreraId == estudiante.CarreraId)
            .OrderBy(x => x.Codigo)
            .ToListAsync();
        if (cursos.Count != ids.Length)
        {
            ModelState.AddModelError(
                "",
                "La selección contiene cursos que no pertenecen a tu carrera o ya no están disponibles.");
        }
        if (await _db.Matriculas.AnyAsync(x =>
            x.EstudianteId == estudiante.Id &&
            ids.Contains(x.CursoId)))
        {
            ModelState.AddModelError(
                "",
                "Alguno de los cursos seleccionados ya está matriculado.");
        }
        return new MatriculaVM
        {
            Estudiante = estudiante,
            Cursos = cursos
        };
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Revisar(int[]? cursoIds)
    {
        var estudiante = await CuentaActual();

        if (estudiante is null) return NotFound();

        var ids = (cursoIds ?? Array.Empty<int>())
            .Distinct()
            .ToArray();
        var modelo = await ValidarSeleccion(estudiante, ids);
        if (!ModelState.IsValid)
            return View(
                "Cursos",
                await Catalogo(estudiante, ids));
        return View(modelo);
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Confirmar(int[]? cursoIds)
    {
        var estudiante = await CuentaActual();
        if (estudiante is null) return NotFound();
        var ids = (cursoIds ?? Array.Empty<int>())
            .Distinct()
            .ToArray();
        await using var transaccion =
            await _db.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);
        var modelo = await ValidarSeleccion(estudiante, ids);
        if (!ModelState.IsValid)
            return View(
                "Cursos",
                await Catalogo(estudiante, ids));
        var fecha = DateTime.Now;
        _db.Matriculas.AddRange(ids.Select(id => new Matricula
        {
            EstudianteId = estudiante.Id,
            CursoId = id,
            Fecha = fecha
        }));
        try
        {
            await _db.SaveChangesAsync();
            await transaccion.CommitAsync();
        }
        catch (DbUpdateException)
        {
            await transaccion.RollbackAsync();

            ModelState.AddModelError(
                "",
                "No se pudo confirmar la matrícula. Actualiza la lista y revisa si ya quedó registrada.");
            return View(
                "Cursos",
                await Catalogo(estudiante, Array.Empty<int>()));
        }
        TempData["Exito"] = "Tu matrícula quedó registrada.";
        return RedirectToAction(nameof(MiMatricula));
    }
    public async Task<IActionResult> MiMatricula()
    {
        var estudiante = await CuentaActual();
        if (estudiante is null) return NotFound();
        ViewBag.Estudiante = estudiante;
        return View(await _db.Matriculas.AsNoTracking()
            .Include(x => x.Curso)
            .ThenInclude(x => x!.Docente)
            .Where(x => x.EstudianteId == estudiante.Id)
            .OrderBy(x => x.Curso!.Codigo)
            .ToListAsync());
    }
}