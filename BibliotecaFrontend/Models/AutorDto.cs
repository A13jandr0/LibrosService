namespace BibliotecaFrontend.Models;

public class AutorDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Nacionalidad { get; set; }
    public DateTime? FechaNacimiento { get; set; }
}