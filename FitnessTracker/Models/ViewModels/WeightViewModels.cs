using System.ComponentModel.DataAnnotations;

namespace FitnessTracker.Models.ViewModels;

public class WeightIndexViewModel
{
    public IReadOnlyList<WeightListItemViewModel> Entries { get; set; } = [];
}

public class WeightListItemViewModel
{
    public int Id { get; set; }

    public DateTime Date { get; set; }

    public decimal Weight { get; set; }
}

public class WeightFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Датата е задължителна.")]
    [DataType(DataType.Date)]
    [Display(Name = "Дата")]
    public DateTime Date { get; set; } = DateTime.Today;

    [Range(25, 350, ErrorMessage = "Въведете реалистично тегло между {1} и {2} кг.")]
    [Display(Name = "Тегло (кг)")]
    public decimal Weight { get; set; }
}
