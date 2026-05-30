using BibliotecaFrontend.Models;
using BibliotecaFrontend.Services;
using Microsoft.AspNetCore.Mvc;
namespace BibliotecaFrontend.Controllers;

public class AutoresController : Controller
{
    private readonly ILibrosApiService _apiService;
    public AutoresController(ILibrosApiService apiService) { _apiService = apiService; }

    public async Task<IActionResult> Index()
    {
        var autores = await _apiService.ObtenerAutoresAsync();
        return View(autores);
    }

    public IActionResult Crear() => View(new CrearAutorViewModel());

    [HttpPost]
    public async Task<IActionResult> Crear(CrearAutorViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        bool creado = await _apiService.CrearAutorAsync(model);
        if (!creado)
        {
            ModelState.AddModelError("", "No se pudo crear el autor en el microservicio.");
            return View(model);
        }
        return RedirectToAction(nameof(Index));
    }
}