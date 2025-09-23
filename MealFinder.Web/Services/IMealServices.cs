using MealFinder.Web.Models;

namespace MealFinder.Web.Services;

public interface IMealService
{
    Task<List<MealListItemVm>> SearchAsync(string query, CancellationToken ct = default);
    Task<MealDetailVm?> GetByIdAsync(string id, CancellationToken ct = default);
}
