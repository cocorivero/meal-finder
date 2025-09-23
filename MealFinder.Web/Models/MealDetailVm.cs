namespace MealFinder.Web.Models;

public class MealDetailVm
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public string? ThumbUrl { get; set; }
    public string Instructions { get; set; } = "";
    public List<(string Ingredient, string Measure)> Ingredients { get; set; } = new();
    public string? SourceUrl { get; set; }
    public string? YouTubeUrl { get; set; }
}
