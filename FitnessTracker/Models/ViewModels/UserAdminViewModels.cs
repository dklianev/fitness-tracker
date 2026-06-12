using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FitnessTracker.Models.ViewModels;

public class AdminUserListItemViewModel
{
    public string Id { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string Roles { get; set; } = string.Empty;

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }
}

public class AdminUserEditViewModel
{
    public string Id { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Изберете роля.")]
    [Display(Name = "Роля")]
    public string Role { get; set; } = "User";

    [Display(Name = "Активен")]
    public bool IsActive { get; set; } = true;

    [ValidateNever]
    public List<SelectListItem> Roles { get; set; } = [];
}
