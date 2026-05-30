namespace BibliotecaFrontend.Models;

public class LibroDto
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string ISBN { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;
    public int AnioPublicacion { get; set; }
    public int CantidadTotal { get; set; }
    public int CantidadDisponible { get; set; }
    public AutorDto? Autor { get; set; }
}