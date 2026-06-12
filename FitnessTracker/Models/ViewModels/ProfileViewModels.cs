using System.ComponentModel.DataAnnotations;
using FitnessTracker.Models.Enums;

namespace FitnessTracker.Models.ViewModels;

public class ProfileEditViewModel
{
    [Display(Name = "Име")]
    [StringLength(80, ErrorMessage = "Името трябва да е до {1} символа.")]
    public string? FirstName { get; set; }

    [Display(Name = "Фамилия")]
    [StringLength(80, ErrorMessage = "Фамилията трябва да е до {1} символа.")]
    public string? LastName { get; set; }

    [Display(Name = "Дата на раждане")]
    [DataType(DataType.Date)]
    public DateTime? DateOfBirth { get; set; }

    [Display(Name = "Пол")]
    public Gender Gender { get; set; }

    [Display(Name = "Височина (см)")]
    [Range(80, 250, ErrorMessage = "Въведете реалистична височина между {1} и {2} см.")]
    public int? Height { get; set; }

    [Display(Name = "Тегло (кг)")]
    [Range(25, 350, ErrorMessage = "Въведете реалистично тегло между {1} и {2} кг.")]
    public decimal? Weight { get; set; }

    [Display(Name = "Цел")]
    public FitnessGoal Goal { get; set; }

    public decimal? Bmi { get; set; }

    public string? BmiCategory { get; set; }
}
