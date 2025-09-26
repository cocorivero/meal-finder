using System.ComponentModel.DataAnnotations;

namespace MealFinder.Web.Models;

public class SearchFormVm
{
    [StringLength(60, ErrorMessage = "Máximo {1} caracteres")]
    public string Query { get; set; } = "";
}
