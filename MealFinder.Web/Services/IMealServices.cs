using MealFinder.Web.Models;

namespace MealFinder.Web.Services;

public interface IMealService
{
    Task<List<MealListItemVm>> SearchAsync(string query, CancellationToken ct = default);
    Task<MealDetailVm?> GetByIdAsync(string id, CancellationToken ct = default);
    Task<List<MealListItemVm>> SearchByFirstLetterAsync(char letter, CancellationToken ct = default);
    // opcional, para “todos” (A..Z)
    Task<List<MealListItemVm>> SearchAllByAlphabetAsync(CancellationToken ct = default);
}
