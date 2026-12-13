using ProyectoFinal_ChavesCamposAndres.Models;

namespace ProyectoFinal_ChavesCamposAndres.ViewModels;
public class CatalogoVM : MatriculaVM
{
    public PaginaVM<Curso> Pagina { get; set; } = new();
    public FiltrosCursosVM Filtros { get; set; } = new();
}