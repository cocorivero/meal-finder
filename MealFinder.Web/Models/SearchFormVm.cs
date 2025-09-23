using System.ComponentModel.DataAnnotations;

namespace MealFinder.Web.Models;

public class SearchFormVm
{
    [Required(ErrorMessage = "Escribe el nombre de un plato para buscar")]
    [StringLength(60, ErrorMessage = "Máximo {1} caracteres")]
    public string Query { get; set; } = "";
}
