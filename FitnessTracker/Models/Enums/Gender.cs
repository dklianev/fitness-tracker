using System.ComponentModel.DataAnnotations;

namespace FitnessTracker.Models.Enums;

public enum Gender
{
    [Display(Name = "Не е посочено")]
    NotSpecified = 0,

    [Display(Name = "Мъж")]
    Male = 1,

    [Display(Name = "Жена")]
    Female = 2,

    [Display(Name = "Друго")]
    Other = 3
}
