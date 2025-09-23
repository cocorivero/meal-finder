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
    public IActionResult Search()
    { return View(new SearchFormVm()); }

    // Results: ahora llama a la API real
    [HttpGet]
    public async Task<IActionResult> Results([FromQuery] SearchFormVm model, CancellationToken ct)
    {
        model.Query = model.Query?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(model.Query))
        {
            ModelState.AddModelError(nameof(model.Query), "Escribe el nombre de un plato para buscar.");
            return View("Search", model);
        }

        if (!ModelState.IsValid)
            return View("Search", model);

        var items = await _meals.SearchAsync(model.Query, ct);

        items.Add(new MealListItemVm
        {
            Id = "fake-noimg",
            Name = "Receta sin imagen (QA)",
            ThumbUrl = null, // <--- sin imagen
            Category = "Test",
            Area = "Test",
            Description = "Elemento de prueba sin imagen para validar el placeholder."
        });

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

    [HttpGet]
    public async Task<IActionResult> Index(string? scope, char? f, CancellationToken ct)
    {
        // scope: "all" para traer todo; por defecto, por letra
        // f: letra (A..Z). Si no viene, usamos 'A'
        var letter = char.ToUpperInvariant(f ?? 'A');

        List<MealListItemVm> items =
            string.Equals(scope, "all", StringComparison.OrdinalIgnoreCase)
            ? await _meals.SearchAllByAlphabetAsync(ct)
            : await _meals.SearchByFirstLetterAsync(letter, ct);

        var vm = new SearchResultsVm
        {
            Query = string.Equals(scope, "all", StringComparison.OrdinalIgnoreCase)
                    ? "Todos los platos"
                    : $"Platos que empiezan con '{letter}'",
            Meals = items
        };

        // Reutilizamos la vista Results para mantener exactamente el mismo estilo
        return View("Results", vm);
    }


}
