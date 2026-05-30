using System.ComponentModel.DataAnnotations;
namespace BibliotecaFrontend.Models;

public class CrearAutorViewModel
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(120)]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(80)]
    public string? Nacionalidad { get; set; }

    public DateTime? FechaNacimiento { get; set; }
}