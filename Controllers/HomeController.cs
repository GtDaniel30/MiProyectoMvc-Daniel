using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MiProyectoMvc.Models;
using MiProyectoMvc.Services;

namespace MiProyectoMvc.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly PokemonService _pokemonService;

    public HomeController(ILogger<HomeController> logger, PokemonService pokemonService)
    {
        _logger = logger;
        _pokemonService = pokemonService;
    }

    public async Task<IActionResult> Index(string? search)
    {
        var modelo = await _pokemonService.GetPokedexAsync(search);
        return View(modelo);
    }

    [HttpGet("pokemon/{name?}")]
    public async Task<IActionResult> Pokemon(string? name)
    {
        var modelo = await _pokemonService.GetPokedexAsync(name);
        return View("Index", modelo);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
