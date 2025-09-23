namespace MealFinder.Web.Models;

public class MealListItemVm
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public string? ThumbUrl { get; set; }
    public string? Category { get; set; }
    public string? Area { get; set; }
    public string? Description { get; set; } // usaremos un resumen corto
}
