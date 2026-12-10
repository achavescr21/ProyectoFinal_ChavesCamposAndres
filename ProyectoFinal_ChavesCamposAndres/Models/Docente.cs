using System.ComponentModel.DataAnnotations;
namespace ProyectoFinal_ChavesCamposAndres.Models;
public class Docente
{
    public int Id { get; set; }
    [Required(ErrorMessage = "Escribe el nombre completo.")]
    [StringLength(100, ErrorMessage = "Error en la cantidad de caracteres.")]
    [Display(Name = "Nombre completo")]
    public string NombreCompleto { get; set; } = string.Empty;
    [Required(ErrorMessage = "Escribe la identificación.")]
    [StringLength(30, ErrorMessage = "Error en la cantidad de caracteres.")]
    [Display(Name = "Identificación")]
    public string Identificacion { get; set; } = string.Empty;
    [Required(ErrorMessage = "Escribe el correo electrónico.")]
    [EmailAddress(ErrorMessage = "Escribe un correo válido.")]
    [StringLength(256, ErrorMessage = "Error en la cantidad de caracteres.")]
    [Display(Name = "Correo electrónico")]
    public string Correo { get; set; } = string.Empty;
    public int? CarreraId { get; set; }
    public Carrera? Carrera { get; set; }
    public string? UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }
}