using Microsoft.EntityFrameworkCore;

namespace ProyectoFinal_ChavesCamposAndres.ViewModels;
public class PaginacionVM
{
    public int Numero { get; set; }
    public int TotalPaginas { get; set; }
    public int TotalRegistros { get; set; }
    public string Accion { get; set; } = "Index";
    public Dictionary<string, string> Filtros { get; set; } = new();
    public Dictionary<string, string> ParametrosPara(int numero)
    {
        var parametros = new Dictionary<string, string>(Filtros);
        parametros["pagina"] = numero.ToString();
        return parametros;
    }
}
public class PaginaVM<T> : PaginacionVM
{
    public List<T> Elementos { get; set; } = new();
    public static async Task<PaginaVM<T>> CrearAsync(
        IQueryable<T> consulta,
        int numero)
    {
        var total = await consulta.CountAsync();
        var paginas = Math.Max(1, (int)Math.Ceiling(total / 5.0));
        numero = Math.Clamp(numero, 1, paginas);
        return new PaginaVM<T>
        {
            Elementos = await consulta
                .Skip((numero - 1) * 5)
                .Take(5)
                .ToListAsync(),
            Numero = numero,
            TotalPaginas = paginas,
            TotalRegistros = total
        };
    }
}