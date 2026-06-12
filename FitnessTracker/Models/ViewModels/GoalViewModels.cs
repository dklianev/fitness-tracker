using System.ComponentModel.DataAnnotations;
using FitnessTracker.Models.Enums;

namespace FitnessTracker.Models.ViewModels;

public class GoalsIndexViewModel
{
    public IReadOnlyList<GoalListItemViewModel> Goals { get; set; } = [];
}

public class GoalListItemViewModel
{
    public int Id { get; set; }

    public GoalType GoalType { get; set; }

    public decimal TargetValue { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime? TargetDate { get; set; }

    public bool IsAchieved { get; set; }

    public decimal ProgressPercent { get; set; }
}

public class GoalFormViewModel
{
    public int Id { get; set; }

    [Display(Name = "Тип цел")]
    public GoalType GoalType { get; set; } = GoalType.WeightLoss;

    [Range(1, 10000, ErrorMessage = "Целевата стойност трябва да е между {1} и {2}.")]
    [Display(Name = "Целева стойност")]
    public decimal TargetValue { get; set; }

    [Required(ErrorMessage = "Началната дата е задължителна.")]
    [DataType(DataType.Date)]
    [Display(Name = "Начална дата")]
    public DateTime StartDate { get; set; } = DateTime.Today;

    [DataType(DataType.Date)]
    [Display(Name = "Крайна дата")]
    public DateTime? TargetDate { get; set; }

    [Display(Name = "Постигната")]
    public bool IsAchieved { get; set; }
}
