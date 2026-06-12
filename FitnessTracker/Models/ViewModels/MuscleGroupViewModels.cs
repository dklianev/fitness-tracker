using System.ComponentModel.DataAnnotations;

namespace FitnessTracker.Models.ViewModels;

public class MuscleGroupFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Името е задължително.")]
    [StringLength(80, ErrorMessage = "Името трябва да е до {1} символа.")]
    [Display(Name = "Име")]
    public string Name { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Описанието трябва да е до {1} символа.")]
    [Display(Name = "Описание")]
    public string? Description { get; set; }
}

public class MuscleGroupListItemViewModel
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public int ExercisesCount { get; set; }
}
