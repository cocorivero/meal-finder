using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MealFinder.Web.Models;
using MealFinder.Web.Services;

namespace MealFinder.Web.Controllers;
[Authorize]
public class MealsController : Controller
{
    private readonly IMealService _meals;

    public MealsController(IMealService meals) => _meals = meals;

    [AllowAnonymous]
    [HttpGet]
    public IActionResult Search()
    { return View(new SearchFormVm()); }
    [HttpGet]
    public async Task<IActionResult> Results([FromQuery] SearchFormVm model, CancellationToken ct)
    {
        model.Query = model.Query?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(model.Query))
        {
            var empty = new SearchResultsVm { Query = "", Meals = new() };
            return View("Results", empty);
        }

        var items = await _meals.SearchAsync(model.Query, ct);

        var vm = new SearchResultsVm
        {
            Query = model.Query,
            Meals = items
        };

        return View(vm);
    }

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

        return View("Results", vm);
    }


}
