using Microsoft.AspNetCore.Mvc.Rendering;

namespace ProyectoFinal_ChavesCamposAndres.ViewModels;
public class FiltrosCursosVM
{
    public string Controlador { get; set; } = "Cursos";
    public string Accion { get; set; } = "Index";
    public string Busqueda { get; set; } = "";
    public int? Creditos { get; set; }
    public int? CarreraId { get; set; }
    public List<SelectListItem> Carreras { get; set; } = new();
}