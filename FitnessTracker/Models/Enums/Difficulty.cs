using System.ComponentModel.DataAnnotations;

namespace FitnessTracker.Models.Enums;

public enum Difficulty
{
    [Display(Name = "Начинаещ")]
    Beginner = 1,

    [Display(Name = "Средно напреднал")]
    Intermediate = 2,

    [Display(Name = "Напреднал")]
    Advanced = 3
}
