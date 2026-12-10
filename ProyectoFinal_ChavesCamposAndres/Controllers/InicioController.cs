using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace ProyectoFinal_ChavesCamposAndres.Controllers;

[Authorize]
public class InicioController : Controller
{
    public IActionResult Index()
    {
        if (User.IsInRole("Administrador"))
        {
            return View("Administrador");
        }
        if (User.IsInRole("Docente"))
        {
            return RedirectToAction("Index", "Docente");
        }
        return RedirectToAction("Index", "Estudiante");
    }
    [AllowAnonymous]
    public IActionResult Error() => View();
}