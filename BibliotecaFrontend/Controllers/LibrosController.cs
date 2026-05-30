using BibliotecaFrontend.Models;
using BibliotecaFrontend.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
namespace BibliotecaFrontend.Controllers;

public class LibrosController : Controller
{
    private readonly ILibrosApiService _apiService;
    public LibrosController(ILibrosApiService apiService) { _apiService = apiService; }

    public async Task<IActionResult> Index(string? titulo, string? autor, string? categoria)
    {
        var resultados = await _apiService.BuscarLibrosAsync(titulo, autor, categoria);
        return View(new BuscarLibroViewModel
        {
            Titulo = titulo,
            Autor = autor,
            Categoria = categoria,
            Resultados = resultados
        });
    }

    public async Task<IActionResult> Crear()
    {
        var model = new CrearLibroViewModel();
        await CargarAutores(model);
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Crear(CrearLibroViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await CargarAutores(model);
            return View(model);
        }
        var (ok, error) = await _apiService.CrearLibroAsync(model);
        if (!ok)
        {
            ModelState.AddModelError("", error ?? "Error al crear el libro.");
            await CargarAutores(model);
            return View(model);
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task CargarAutores(CrearLibroViewModel model)
    {
        var autores = await _apiService.ObtenerAutoresAsync();
        model.Autores = autores.Select(a => new SelectListItem
        {
            Value = a.Id.ToString(),
            Text = a.Nombre
        }).ToList();
    }
}