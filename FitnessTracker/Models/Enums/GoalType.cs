using System.ComponentModel.DataAnnotations;

namespace FitnessTracker.Models.Enums;

public enum GoalType
{
    [Display(Name = "Отслабване")]
    WeightLoss = 1,

    [Display(Name = "Покачване на тегло")]
    WeightGain = 2,

    [Display(Name = "Честота на тренировки")]
    WorkoutFrequency = 3
}
