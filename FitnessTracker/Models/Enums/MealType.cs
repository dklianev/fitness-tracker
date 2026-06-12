using System.ComponentModel.DataAnnotations;

namespace FitnessTracker.Models.Enums;

public enum MealType
{
    [Display(Name = "Закуска")]
    Breakfast = 1,

    [Display(Name = "Обяд")]
    Lunch = 2,

    [Display(Name = "Вечеря")]
    Dinner = 3,

    [Display(Name = "Междинно хранене")]
    Snack = 4
}
