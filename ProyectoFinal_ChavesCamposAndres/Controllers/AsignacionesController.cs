using System.Data;
using ProyectoFinal_ChavesCamposAndres.Data;
using ProyectoFinal_ChavesCamposAndres.Models;
using ProyectoFinal_ChavesCamposAndres.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ProyectoFinal_ChavesCamposAndres.Controllers;
[Authorize(Roles = "Administrador")]
public class AsignacionesController : Controller
{
    private readonly AplicacionDbContext _db;
    public AsignacionesController(AplicacionDbContext db) => _db = db;
    private async Task PrepararDocentes(Curso curso)
    {
        ViewBag.Curso = curso.Codigo + " — " + curso.Nombre;
        ViewBag.Carrera = await _db.Carreras
            .Where(x => x.Id == curso.CarreraId)
            .Select(x => x.Nombre)
            .FirstAsync();
        ViewBag.Opciones = new SelectList(
            await _db.Docentes.AsNoTracking()
                .Where(x => x.CarreraId == curso.CarreraId)
                .OrderBy(x => x.NombreCompleto)
                .ToListAsync(),
            "Id",
            "NombreCompleto");
    }
    public async Task<IActionResult> Docente(int id)
    {
        var curso = await _db.Cursos.FindAsync(id);
        if (curso is null) return NotFound();
        await PrepararDocentes(curso);
        return View(new AsignacionVM
        {
            Id = id,
            SeleccionId = curso.DocenteId ?? 0
        });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Docente(AsignacionVM modelo)
    {
        await using var transaccion =
            await _db.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);
        var curso = await _db.Cursos.FindAsync(modelo.Id);
        if (curso is null) return NotFound();
        await PrepararDocentes(curso);
        if (modelo.SeleccionId < 0 ||
            (modelo.SeleccionId > 0 &&
            !await _db.Docentes.AnyAsync(x =>
                x.Id == modelo.SeleccionId &&
                x.CarreraId == curso.CarreraId)))
        {
            ModelState.AddModelError(
                nameof(modelo.SeleccionId),
                "El docente debe pertenecer a la carrera del curso.");
        }
        if (!ModelState.IsValid) return View(modelo);
        curso.DocenteId =
            modelo.SeleccionId == 0 ? null : modelo.SeleccionId;
        try
        {
            await _db.SaveChangesAsync();
            await transaccion.CommitAsync();
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(
                "",
                "No se pudo guardar la asignación.");
            return View(modelo);
        }
        TempData["Exito"] = "La asignación del docente quedó guardada.";
        return RedirectToAction("Index", "Cursos");
    }
}