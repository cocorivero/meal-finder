using System.Net;
using System.Text.Json;
using MealFinder.Web.Models;
using Microsoft.Extensions.Logging;

namespace MealFinder.Web.Services;

public class MealDbService : IMealService
{
    private readonly HttpClient _http;
    private readonly ILogger<MealDbService> _logger;
    private static readonly JsonSerializerOptions _json = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public MealDbService(HttpClient http, ILogger<MealDbService> logger)
    {
        _http = http;
        _logger = logger;
    }

    public async Task<List<MealListItemVm>> SearchAsync(string query, CancellationToken ct = default)
    {
        var q = (query ?? "").Trim();
        if (string.IsNullOrWhiteSpace(q)) return new();

        try
        {
            using var resp = await _http.GetAsync($"search.php?s={Uri.EscapeDataString(q)}", ct);
            if (!resp.IsSuccessStatusCode)
            {
                _logger.LogWarning("MealDB search failed: {Status}", resp.StatusCode);
                return new();
            }

            await using var stream = await resp.Content.ReadAsStreamAsync(ct);
            var data = await JsonSerializer.DeserializeAsync<MealDbSearchResponse>(stream, _json, ct);

            if (data?.meals is null) return new();

            // Mapear a tarjetas (lista)
            return data.meals.Select(m => new MealListItemVm
            {
                Id = m.idMeal,
                Name = m.strMeal,
                ThumbUrl = m.strMealThumb,
                Category = m.strCategory,
                Area = m.strArea,
                Description = Truncate(m.strInstructions, 180)
            }).ToList();
        }
        catch (TaskCanceledException) when (!ct.IsCancellationRequested)
        {
            _logger.LogWarning("MealDB search timed out");
            return new();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "MealDB search error");
            return new();
        }
    }

    public async Task<MealDetailVm?> GetByIdAsync(string id, CancellationToken ct = default)
    {
        var safeId = (id ?? "").Trim();
        if (string.IsNullOrWhiteSpace(safeId)) return null;

        try
        {
            using var resp = await _http.GetAsync($"lookup.php?i={Uri.EscapeDataString(safeId)}", ct);
            if (!resp.IsSuccessStatusCode)
            {
                _logger.LogWarning("MealDB lookup failed: {Status}", resp.StatusCode);
                return null;
            }

            await using var stream = await resp.Content.ReadAsStreamAsync(ct);
            var data = await JsonSerializer.DeserializeAsync<MealDbSearchResponse>(stream, _json, ct);

            var meal = data?.meals?.FirstOrDefault();
            if (meal is null) return null;

            return new MealDetailVm
            {
                Id = meal.idMeal,
                Name = meal.strMeal,
                ThumbUrl = meal.strMealThumb,
                Instructions = meal.strInstructions ?? "",
                Ingredients = BuildIngredients(meal),
                SourceUrl = meal.strSource,
                YouTubeUrl = meal.strYoutube
            };
        }
        catch (TaskCanceledException) when (!ct.IsCancellationRequested)
        {
            _logger.LogWarning("MealDB lookup timed out");
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "MealDB lookup error");
            return null;
        }
    }

    private static string? Truncate(string? input, int max)
    {
        if (string.IsNullOrWhiteSpace(input)) return null;
        var s = input.Trim();
        return s.Length <= max ? s : s.Substring(0, max) + "…";
    }

    private static List<(string Ingredient, string Measure)> BuildIngredients(MealDbMeal m)
    {
        var result = new List<(string, string)>();
        // Recorremos 1..20 y tomamos pares no vacíos
        for (int i = 1; i <= 20; i++)
        {
            var ing = GetProp(m, $"strIngredient{i}");
            var mea = GetProp(m, $"strMeasure{i}");
            if (!string.IsNullOrWhiteSpace(ing))
            {
                result.Add((ing!.Trim(), (mea ?? "").Trim()));
            }
        }
        return result;
    }

    private static string? GetProp(MealDbMeal m, string name)
        => (string?)typeof(MealDbMeal).GetProperty(name)?.GetValue(m);

    public async Task<List<MealListItemVm>> SearchByFirstLetterAsync(char letter, CancellationToken ct = default)
    {
        var l = char.ToLowerInvariant(letter);
        try
        {
            using var resp = await _http.GetAsync($"search.php?f={Uri.EscapeDataString(l.ToString())}", ct);
            if (!resp.IsSuccessStatusCode) return new();

            await using var stream = await resp.Content.ReadAsStreamAsync(ct);
            var data = await JsonSerializer.DeserializeAsync<MealDbSearchResponse>(stream, _json, ct);

            if (data?.meals is null) return new();

            return data.meals.Select(m => new MealListItemVm
            {
                Id = m.idMeal,
                Name = m.strMeal,
                ThumbUrl = m.strMealThumb,
                Category = m.strCategory,
                Area = m.strArea,
                Description = Truncate(m.strInstructions, 180)
            }).ToList();
        }
        catch { return new(); }
    }

    public async Task<List<MealListItemVm>> SearchAllByAlphabetAsync(CancellationToken ct = default)
    {
        var dict = new Dictionary<string, MealListItemVm>(StringComparer.Ordinal);
        for (char c = 'a'; c <= 'z'; c++)
        {
            var chunk = await SearchByFirstLetterAsync(c, ct);
            foreach (var item in chunk)
                dict[item.Id] = item; // evita duplicados por Id
        }
        return dict.Values.OrderBy(v => v.Name).ToList();
    }


}
