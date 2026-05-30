using BibliotecaFrontend.Models;
namespace BibliotecaFrontend.Services;

public interface ILibrosApiService
{
    Task<List<AutorDto>> ObtenerAutoresAsync();
    Task<bool> CrearAutorAsync(CrearAutorViewModel model);
    Task<List<LibroDto>> ObtenerLibrosAsync();
    Task<List<LibroDto>> BuscarLibrosAsync(string? titulo, string? autor, string? categoria);
    Task<(bool ok, string? error)> CrearLibroAsync(CrearLibroViewModel model);
}