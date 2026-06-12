using System.ComponentModel.DataAnnotations;
using FitnessTracker.Models.Enums;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FitnessTracker.Models.ViewModels;

public class WorkoutPlansIndexViewModel
{
    public IReadOnlyList<WorkoutPlanListItemViewModel> Plans { get; set; } = [];
}

public class WorkoutPlanListItemViewModel
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public DateTime CreatedAt { get; set; }

    public int ExerciseCount { get; set; }
}

public class WorkoutPlanDetailsViewModel
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public IReadOnlyList<WorkoutPlanExerciseDetailsViewModel> Exercises { get; set; } = [];
}

public class WorkoutPlanExerciseDetailsViewModel
{
    public string ExerciseName { get; set; } = string.Empty;

    public PlanDayOfWeek DayOfWeek { get; set; }

    public int Sets { get; set; }

    public int Reps { get; set; }
}

public class WorkoutPlanFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Името е задължително.")]
    [StringLength(120, ErrorMessage = "Името трябва да е до {1} символа.")]
    [Display(Name = "Име")]
    public string Name { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessage = "Описанието трябва да е до {1} символа.")]
    [Display(Name = "Описание")]
    public string? Description { get; set; }

    public List<WorkoutPlanExerciseInputViewModel> Exercises { get; set; } = DefaultExerciseRows();

    [ValidateNever]
    public List<SelectListItem> ExerciseOptions { get; set; } = [];

    public static List<WorkoutPlanExerciseInputViewModel> DefaultExerciseRows()
    {
        return Enumerable.Range(0, 7).Select(_ => new WorkoutPlanExerciseInputViewModel()).ToList();
    }
}

public class WorkoutPlanExerciseInputViewModel
{
    public int? ExerciseId { get; set; }

    public PlanDayOfWeek DayOfWeek { get; set; } = PlanDayOfWeek.Monday;

    [Range(1, 20, ErrorMessage = "Сериите трябва да са между {1} и {2}.")]
    public int Sets { get; set; } = 3;

    [Range(1, 200, ErrorMessage = "Повторенията трябва да са между {1} и {2}.")]
    public int Reps { get; set; } = 10;
}
