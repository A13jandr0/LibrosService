using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
namespace BibliotecaFrontend.Models;

public class CrearLibroViewModel
{
    [Required(ErrorMessage = "El título es obligatorio.")]
    [StringLength(150)]
    public string Titulo { get; set; } = string.Empty;

    [Required(ErrorMessage = "El ISBN es obligatorio.")]
    [StringLength(20)]
    public string ISBN { get; set; } = string.Empty;

    [Required(ErrorMessage = "La categoría es obligatoria.")]
    [StringLength(80)]
    public string Categoria { get; set; } = string.Empty;

    [Range(1000, 2100)]
    public int AnioPublicacion { get; set; }

    [Range(1, 1000)]
    public int CantidadTotal { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un autor.")]
    public int AutorId { get; set; }

    public List<SelectListItem> Autores { get; set; } = new();
}