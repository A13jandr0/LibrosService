namespace BibliotecaFrontend.Models;

public class BuscarLibroViewModel
{
    public string? Titulo { get; set; }
    public string? Autor { get; set; }
    public string? Categoria { get; set; }
    public List<LibroDto> Resultados { get; set; } = new();
}