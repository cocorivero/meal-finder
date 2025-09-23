using Microsoft.AspNetCore.Mvc;
using MealFinder.Web.Models;

namespace MealFinder.Web.Controllers;

public class MealsController : Controller
{
    // Page 2: Search
    [HttpGet]
    public IActionResult Search()
        => View(new SearchFormVm());

    // Page 3: Results (por ahora sin API; mostramos UI y, si pones "demo", simulamos datos)
    [HttpGet]
    public IActionResult Results([FromQuery] SearchFormVm model)
    {
        if (!ModelState.IsValid)
            return View("Search", model);

        var vm = new SearchResultsVm { Query = model.Query };

        // TEMP: datos de ejemplo para ver la UI (borra esto cuando conectemos TheMealDB)
        if (string.Equals(model.Query, "demo", StringComparison.OrdinalIgnoreCase))
        {
            vm.Meals = new()
            {
                new MealListItemVm
                {
                    Id = "52772",
                    Name = "Spaghetti Carbonara",
                    ThumbUrl = "https://www.themealdb.com/images/media/meals/llcbn01574260722.jpg",
                    Category = "Pasta",
                    Area = "Italian",
                    Description = "Clásica pasta cremosa con panceta y parmesano."
                },
                new MealListItemVm
                {
                    Id = "52944",
                    Name = "Tuna Nicoise",
                    ThumbUrl = "https://www.themealdb.com/images/media/meals/yypwwq1511304979.jpg",
                    Category = "Salad",
                    Area = "French",
                    Description = "Ensalada fresca con atún, huevo y judías verdes."
                }
            };
        }

        return View(vm);
    }

    // Page 4: Details (placeholder tipado)
    [HttpGet]
    public IActionResult Details(string id)
    {
        if (string.IsNullOrWhiteSpace(id)) return BadRequest();
        return View(new MealDetailVm { Id = id });
    }

    // Page 1: Login (placeholder)
    [HttpGet]
    public IActionResult Login() => View();
}
