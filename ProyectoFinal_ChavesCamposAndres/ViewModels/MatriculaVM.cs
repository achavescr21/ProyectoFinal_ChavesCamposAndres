using ProyectoFinal_ChavesCamposAndres.Models;

namespace ProyectoFinal_ChavesCamposAndres.ViewModels;
public class MatriculaVM
{
    public Estudiante Estudiante { get; set; } = new();
    public List<Curso> Cursos { get; set; } = new();
    public HashSet<int> Seleccionados { get; set; } = new();
    public HashSet<int> Matriculados { get; set; } = new();
    public long TotalCreditos => Cursos.Sum(x => (long)x.Creditos);
}