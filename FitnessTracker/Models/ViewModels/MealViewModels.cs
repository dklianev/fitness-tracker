using System.ComponentModel.DataAnnotations;
using FitnessTracker.Models.Enums;

namespace FitnessTracker.Models.ViewModels;

public class MealsIndexViewModel
{
    [DataType(DataType.Date)]
    public DateTime Date { get; set; } = DateTime.Today;

    public IReadOnlyList<MealListItemViewModel> Meals { get; set; } = [];

    public int TotalCalories { get; set; }

    public decimal TotalProtein { get; set; }

    public decimal TotalCarbs { get; set; }

    public decimal TotalFat { get; set; }
}

public class MealListItemViewModel
{
    public int Id { get; set; }

    public DateTime Date { get; set; }

    public MealType MealType { get; set; }

    public string FoodName { get; set; } = string.Empty;

    public int Calories { get; set; }

    public decimal Protein { get; set; }

    public decimal Carbs { get; set; }

    public decimal Fat { get; set; }
}

public class MealFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Датата е задължителна.")]
    [DataType(DataType.Date)]
    [Display(Name = "Дата")]
    public DateTime Date { get; set; } = DateTime.Today;

    [Display(Name = "Тип хранене")]
    public MealType MealType { get; set; } = MealType.Breakfast;

    [Required(ErrorMessage = "Името на храната е задължително.")]
    [StringLength(160, ErrorMessage = "Името трябва да е до {1} символа.")]
    [Display(Name = "Храна")]
    public string FoodName { get; set; } = string.Empty;

    [Range(0, 5000, ErrorMessage = "Калориите трябва да са между {1} и {2}.")]
    [Display(Name = "Калории")]
    public int Calories { get; set; }

    [Range(0, 1000, ErrorMessage = "Протеинът трябва да е между {1} и {2} г.")]
    [Display(Name = "Протеин (г)")]
    public decimal Protein { get; set; }

    [Range(0, 1000, ErrorMessage = "Въглехидратите трябва да са между {1} и {2} г.")]
    [Display(Name = "Въглехидрати (г)")]
    public decimal Carbs { get; set; }

    [Range(0, 1000, ErrorMessage = "Мазнините трябва да са между {1} и {2} г.")]
    [Display(Name = "Мазнини (г)")]
    public decimal Fat { get; set; }
}
