using Microsoft.AspNetCore.Mvc;
using MealFinder.Web.Models;
using MealFinder.Web.Services;

namespace MealFinder.Web.Controllers;

public class MealsController : Controller
{
    private readonly IMealService _meals;

    public MealsController(IMealService meals) => _meals = meals;

    // Search (igual que antes)
    [HttpGet]
    public IActionResult Search() => View(new SearchFormVm());

    // Results: ahora llama a la API real
    [HttpGet]
    public async Task<IActionResult> Results([FromQuery] SearchFormVm model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return View("Search", model);

        var items = await _meals.SearchAsync(model.Query, ct);

        var vm = new SearchResultsVm
        {
            Query = model.Query,
            Meals = items
        };

        return View(vm);
    }

    // Details: trae receta por id
    [HttpGet]
    public async Task<IActionResult> Details(string id, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(id)) return BadRequest();

        var meal = await _meals.GetByIdAsync(id, ct);
        if (meal is null) return NotFound();

        return View(meal);
    }

    [HttpGet]
    public IActionResult Login() => View();
    
}
