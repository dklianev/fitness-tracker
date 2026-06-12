using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FitnessTracker.Models.ViewModels;

public class WorkoutsIndexViewModel
{
    public IReadOnlyList<WorkoutListItemViewModel> Workouts { get; set; } = [];
}

public class WorkoutListItemViewModel
{
    public int Id { get; set; }

    public DateTime Date { get; set; }

    public int DurationMinutes { get; set; }

    public decimal TotalCalories { get; set; }

    public string ExercisesSummary { get; set; } = string.Empty;
}

public class WorkoutDetailsViewModel
{
    public int Id { get; set; }

    public DateTime Date { get; set; }

    public int DurationMinutes { get; set; }

    public string? Notes { get; set; }

    public decimal TotalCalories { get; set; }

    public IReadOnlyList<WorkoutExerciseDetailsViewModel> Exercises { get; set; } = [];
}

public class WorkoutExerciseDetailsViewModel
{
    public string ExerciseName { get; set; } = string.Empty;

    public int Sets { get; set; }

    public int Reps { get; set; }

    public decimal? Weight { get; set; }

    public int? DurationMinutes { get; set; }
}

public class WorkoutFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Датата е задължителна.")]
    [DataType(DataType.Date)]
    [Display(Name = "Дата")]
    public DateTime Date { get; set; } = DateTime.Today;

    [Range(1, 600, ErrorMessage = "Продължителността трябва да е между {1} и {2} минути.")]
    [Display(Name = "Продължителност (минути)")]
    public int DurationMinutes { get; set; } = 45;

    [StringLength(1000, ErrorMessage = "Бележките трябва да са до {1} символа.")]
    [Display(Name = "Бележки")]
    public string? Notes { get; set; }

    public List<WorkoutExerciseInputViewModel> Exercises { get; set; } = DefaultExerciseRows();

    [ValidateNever]
    public List<SelectListItem> ExerciseOptions { get; set; } = [];

    public static List<WorkoutExerciseInputViewModel> DefaultExerciseRows()
    {
        return Enumerable.Range(0, 5).Select(_ => new WorkoutExerciseInputViewModel()).ToList();
    }
}

public class WorkoutExerciseInputViewModel
{
    [Display(Name = "Упражнение")]
    public int? ExerciseId { get; set; }

    [Range(1, 20, ErrorMessage = "Сериите трябва да са между {1} и {2}.")]
    [Display(Name = "Серии")]
    public int Sets { get; set; } = 3;

    [Range(1, 200, ErrorMessage = "Повторенията трябва да са между {1} и {2}.")]
    [Display(Name = "Повторения")]
    public int Reps { get; set; } = 10;

    [Range(0, 500, ErrorMessage = "Тежестта трябва да е между {1} и {2} кг.")]
    [Display(Name = "Тежест (кг)")]
    public decimal? Weight { get; set; }

    [Range(1, 600, ErrorMessage = "Времето трябва да е между {1} и {2} минути.")]
    [Display(Name = "Минути")]
    public int? DurationMinutes { get; set; }
}
