using System.Collections.Generic;

namespace MealFinder.Web.Models;

public class SearchResultsVm
{
  public string Query { get; set; } = "";
  public List<MealListItemVm> Meals { get; set; } = new();
}