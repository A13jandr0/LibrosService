using System.Net.Http.Json;
using BibliotecaFrontend.Models;
namespace BibliotecaFrontend.Services;

public class LibrosApiService : ILibrosApiService
{
    private readonly HttpClient _httpClient;
    public LibrosApiService(HttpClient httpClient) { _httpClient = httpClient; }

    public async Task<List<AutorDto>> ObtenerAutoresAsync() =>
        await _httpClient.GetFromJsonAsync<List<AutorDto>>("api/autores") ?? new();

    public async Task<bool> CrearAutorAsync(CrearAutorViewModel model)
    {
        var response = await _httpClient.PostAsJsonAsync("api/autores", model);
        return response.IsSuccessStatusCode;
    }

    public async Task<List<LibroDto>> ObtenerLibrosAsync() =>
        await _httpClient.GetFromJsonAsync<List<LibroDto>>("api/libros") ?? new();

    public async Task<List<LibroDto>> BuscarLibrosAsync(string? titulo, string? autor, string? categoria)
    {
        var query = $"api/libros/buscar?titulo={Uri.EscapeDataString(titulo ?? "")}&autor={Uri.EscapeDataString(autor ?? "")}&categoria={Uri.EscapeDataString(categoria ?? "")}";
        return await _httpClient.GetFromJsonAsync<List<LibroDto>>(query) ?? new();
    }

    public async Task<(bool ok, string? error)> CrearLibroAsync(CrearLibroViewModel model)
    {
        var response = await _httpClient.PostAsJsonAsync("api/libros", model);
        if (response.IsSuccessStatusCode) return (true, null);
        var error = await response.Content.ReadAsStringAsync();
        return (false, error);
    }
}