using System.ComponentModel.DataAnnotations;

namespace FitnessTracker.Models.Enums;

public enum FitnessGoal
{
    [Display(Name = "Отслабване")]
    Lose = 1,

    [Display(Name = "Покачване")]
    Gain = 2,

    [Display(Name = "Поддържане")]
    Maintain = 3
}
