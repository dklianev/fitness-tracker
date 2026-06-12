using System.ComponentModel.DataAnnotations;
using FitnessTracker.Models.Enums;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FitnessTracker.Models.ViewModels;

public class ExercisesIndexViewModel
{
    public int? MuscleGroupId { get; set; }

    public Difficulty? Difficulty { get; set; }

    public string? Search { get; set; }

    [ValidateNever]
    public List<SelectListItem> MuscleGroups { get; set; } = [];

    public IReadOnlyList<ExerciseListItemViewModel> Exercises { get; set; } = [];
}

public class ExerciseListItemViewModel
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string MuscleGroupName { get; set; } = string.Empty;

    public Difficulty Difficulty { get; set; }

    public decimal CaloriesPerMinute { get; set; }

    public string? ImageUrl { get; set; }
}

public class AdminExerciseFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Името е задължително.")]
    [StringLength(120, ErrorMessage = "Името трябва да е до {1} символа.")]
    [Display(Name = "Име")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Описанието е задължително.")]
    [StringLength(1000, ErrorMessage = "Описанието трябва да е до {1} символа.")]
    [Display(Name = "Описание")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Изберете мускулна група.")]
    [Display(Name = "Мускулна група")]
    public int MuscleGroupId { get; set; }

    [Display(Name = "Трудност")]
    public Difficulty Difficulty { get; set; } = Difficulty.Beginner;

    [Range(0.1, 30, ErrorMessage = "Калориите в минута трябва да са между {1} и {2}.")]
    [Display(Name = "Калории/минута")]
    public decimal CaloriesPerMinute { get; set; }

    [RegularExpression(@"^(https?://.+|/(?!/).+)$", ErrorMessage = "Въведете валиден абсолютен или локален URL адрес.")]
    [StringLength(500, ErrorMessage = "URL адресът трябва да е до {1} символа.")]
    [Display(Name = "URL на изображение")]
    public string? ImageUrl { get; set; }

    [Display(Name = "Публично")]
    public bool IsPublic { get; set; } = true;

    [ValidateNever]
    public List<SelectListItem> MuscleGroups { get; set; } = [];
}
