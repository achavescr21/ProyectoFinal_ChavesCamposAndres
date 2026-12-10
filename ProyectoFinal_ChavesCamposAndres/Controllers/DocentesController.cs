using System.Data;
using ProyectoFinal_ChavesCamposAndres.Data;
using ProyectoFinal_ChavesCamposAndres.Models;
using ProyectoFinal_ChavesCamposAndres.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ProyectoFinal_ChavesCamposAndres.Controllers;

[Authorize(Roles = "Administrador")]
public class DocentesController : Controller
{
    private readonly AplicacionDbContext _db;
    private readonly UserManager<Usuario> _usuarios;
    public DocentesController(
        AplicacionDbContext db,
        UserManager<Usuario> usuarios)
    {
        _db = db;
        _usuarios = usuarios;
    }
    public async Task<IActionResult> Index() =>
        View(await _db.Docentes.AsNoTracking()
            .Include(x => x.Carrera)
            .OrderBy(x => x.NombreCompleto)
            .ToListAsync());
    public IActionResult Crear() =>
        View("Formulario", new Docente());
    public async Task<IActionResult> Editar(int id)
    {
        var docente = await _db.Docentes.FindAsync(id);
        return docente is null
            ? NotFound()
            : View("Formulario", docente);
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Guardar(
        [Bind("Id,NombreCompleto,Identificacion,Correo")] Docente entrada)
    {
        var docente = entrada.Id == 0
            ? new Docente()
            : await _db.Docentes.FindAsync(entrada.Id);
        if (docente is null) return NotFound();
        entrada.NombreCompleto = (entrada.NombreCompleto ?? "").Trim();
        entrada.Identificacion = (entrada.Identificacion ?? "").Trim();
        entrada.Correo = (entrada.Correo ?? "").Trim();
        if (await _db.Docentes.AnyAsync(x =>
            x.Id != entrada.Id &&
            x.Identificacion == entrada.Identificacion))
        {
            ModelState.AddModelError(
                nameof(entrada.Identificacion),
                "La identificación ya está registrada.");
        }
        if (await _db.Docentes.AnyAsync(x =>
            x.Id != entrada.Id &&
            x.Correo == entrada.Correo))
        {
            ModelState.AddModelError(
                nameof(entrada.Correo),
                "El correo ya está registrado para otro docente.");
        }
        var cuenta = await _usuarios.FindByEmailAsync(entrada.Correo);
        if (cuenta is not null && cuenta.Id != docente.UsuarioId)
        {
            ModelState.AddModelError(
                nameof(entrada.Correo),
                "El correo pertenece a otra cuenta.");
        }
        if (!ModelState.IsValid)
            return View("Formulario", entrada);
        await using var transaccion =
            await _db.Database.BeginTransactionAsync();
        if (docente.UsuarioId is not null)
        {
            var usuario =
                await _usuarios.FindByIdAsync(docente.UsuarioId);
            if (usuario is null) return NotFound();
            usuario.NombreCompleto = entrada.NombreCompleto;
            usuario.Email = entrada.Correo;
            usuario.UserName = entrada.Correo;
            var resultado = await _usuarios.UpdateAsync(usuario);
            if (!resultado.Succeeded)
            {
                foreach (var error in resultado.Errors)
                    ModelState.AddModelError("", error.Description);

                return View("Formulario", entrada);
            }
        }
        docente.NombreCompleto = entrada.NombreCompleto;
        docente.Identificacion = entrada.Identificacion;
        docente.Correo = entrada.Correo;
        if (entrada.Id == 0)
            _db.Docentes.Add(docente);
        try
        {
            await _db.SaveChangesAsync();
            await transaccion.CommitAsync();
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(
                "",
                "No se pudo guardar el docente. Revisa sus datos.");

            return View("Formulario", entrada);
        }
        TempData["Exito"] = "Los datos del docente quedaron guardados.";
        return RedirectToAction(nameof(Index));
    }
    private async Task PrepararCarreras(Docente docente)
    {
        ViewBag.Nombre = docente.NombreCompleto;
        ViewBag.Opciones = new SelectList(
            await _db.Carreras.AsNoTracking()
                .OrderBy(x => x.Nombre)
                .ToListAsync(),
            "Id",
            "Nombre");
    }
    public async Task<IActionResult> AsignarCarrera(int id)
    {
        var docente = await _db.Docentes.FindAsync(id);
        if (docente is null) return NotFound();
        await PrepararCarreras(docente);
        return View(new AsignacionVM
        {
            Id = id,
            SeleccionId = docente.CarreraId ?? 0
        });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AsignarCarrera(AsignacionVM modelo)
    {
        await using var transaccion =
            await _db.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);
        var docente = await _db.Docentes.FindAsync(modelo.Id);
        if (docente is null) return NotFound();
        await PrepararCarreras(docente);
        if (modelo.SeleccionId < 0 ||
            (modelo.SeleccionId > 0 &&
            !await _db.Carreras.AnyAsync(x =>
                x.Id == modelo.SeleccionId)))
        {
            ModelState.AddModelError(
                nameof(modelo.SeleccionId),
                "Selecciona una carrera válida.");
        }
        if (await _db.Cursos.AnyAsync(x =>
            x.DocenteId == docente.Id &&
            x.CarreraId != modelo.SeleccionId))
        {
            ModelState.AddModelError(
                nameof(modelo.SeleccionId),
                "Primero retira las asignaciones de cursos de la carrera anterior.");
        }
        if (!ModelState.IsValid) return View(modelo);
        docente.CarreraId =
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
        TempData["Exito"] = "La carrera del docente quedó actualizada.";
        return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> HabilitarAcceso(int id)
    {
        var docente = await _db.Docentes.FindAsync(id);
        if (docente is null) return NotFound();
        if (docente.UsuarioId is not null)
            return RedirectToAction(nameof(Index));
        ViewBag.Nombre = docente.NombreCompleto;
        ViewBag.Correo = docente.Correo;
        return View(new AccesoDocenteVM { Id = id });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> HabilitarAcceso(AccesoDocenteVM modelo)
    {
        var docente = await _db.Docentes.FindAsync(modelo.Id);
        if (docente is null) return NotFound();
        if (docente.UsuarioId is not null)
            return RedirectToAction(nameof(Index));
        ViewBag.Nombre = docente.NombreCompleto;
        ViewBag.Correo = docente.Correo;
        if (await _usuarios.FindByEmailAsync(docente.Correo) is not null)
        {
            ModelState.AddModelError(
                "",
                "El correo ya pertenece a una cuenta. Revisa los datos del docente.");
        }
        if (!ModelState.IsValid) return View(modelo);
        await using var transaccion =
            await _db.Database.BeginTransactionAsync();
        var usuario = new Usuario
        {
            NombreCompleto = docente.NombreCompleto,
            UserName = docente.Correo,
            Email = docente.Correo
        };
        var resultado =
            await _usuarios.CreateAsync(usuario, modelo.Clave);
        if (!resultado.Succeeded)
        {
            foreach (var error in resultado.Errors)
                ModelState.AddModelError(
                    nameof(modelo.Clave),
                    error.Description);
            return View(modelo);
        }
        resultado =
            await _usuarios.AddToRoleAsync(usuario, "Docente");
        if (!resultado.Succeeded)
        {
            ModelState.AddModelError(
                "",
                "No se pudo habilitar el acceso.");

            return View(modelo);
        }
        docente.UsuarioId = usuario.Id;
        try
        {
            await _db.SaveChangesAsync();
            await transaccion.CommitAsync();
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(
                "",
                "No se pudo vincular la cuenta del docente.");

            return View(modelo);
        }
        TempData["Exito"] =
            "El docente ya puede iniciar sesión con su correo y contraseña.";

        return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Eliminar(int id)
    {
        var docente = await _db.Docentes.FindAsync(id);
        if (docente is null) return NotFound();
        ViewBag.Bloqueado =
            await _db.Cursos.AnyAsync(x => x.DocenteId == id);
        return View(docente);
    }
    [HttpPost, ActionName("Eliminar"), ValidateAntiForgeryToken]
    public async Task<IActionResult> EliminarConfirmado(int id)
    {
        var docente = await _db.Docentes.FindAsync(id);
        if (docente is null) return NotFound();
        ViewBag.Bloqueado =
            await _db.Cursos.AnyAsync(x => x.DocenteId == id);
        if (ViewBag.Bloqueado is true)
            return View(docente);
        await using var transaccion =
            await _db.Database.BeginTransactionAsync();
        try
        {
            _db.Docentes.Remove(docente);
            await _db.SaveChangesAsync();
            if (docente.UsuarioId is not null)
            {
                var usuario =
                    await _usuarios.FindByIdAsync(docente.UsuarioId);
                if (usuario is not null)
                {
                    var resultado =
                        await _usuarios.DeleteAsync(usuario);
                    if (!resultado.Succeeded)
                    {
                        ModelState.AddModelError(
                            "",
                            "No se pudo eliminar la cuenta vinculada.");
                        return View(docente);
                    }
                }
            }
            await transaccion.CommitAsync();
        }
        catch (DbUpdateException)
        {
            ViewBag.Bloqueado = true;
            ModelState.AddModelError(
                "",
                "El docente tiene información relacionada y no puede eliminarse.");

            return View(docente);
        }
        TempData["Exito"] = "El docente quedó eliminado.";
        return RedirectToAction(nameof(Index));
    }
}