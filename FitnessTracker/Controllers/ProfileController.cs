using FitnessTracker.Models.Entities;
using FitnessTracker.Models.ViewModels;
using FitnessTracker.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace FitnessTracker.Controllers;

[Authorize]
public class ProfileController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IBmiCalculator _bmiCalculator;

    public ProfileController(UserManager<ApplicationUser> userManager, IBmiCalculator bmiCalculator)
    {
        _userManager = userManager;
        _bmiCalculator = bmiCalculator;
    }

    public async Task<IActionResult> Edit()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return Challenge();
        }

        var bmi = _bmiCalculator.Calculate(user.Weight, user.Height);
        return View(new ProfileEditViewModel
        {
            FirstName = user.FirstName,
            LastName = user.LastName,
            DateOfBirth = user.DateOfBirth,
            Gender = user.Gender,
            Height = user.Height,
            Weight = user.Weight,
            Goal = user.Goal,
            Bmi = bmi,
            BmiCategory = _bmiCalculator.GetCategory(bmi)
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ProfileEditViewModel model)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return Challenge();
        }

        if (model.DateOfBirth.HasValue && model.DateOfBirth.Value.Date > DateTime.Today)
        {
            ModelState.AddModelError(nameof(model.DateOfBirth), "Датата на раждане не може да бъде в бъдещето.");
        }

        if (!Enum.IsDefined(model.Gender))
        {
            ModelState.AddModelError(nameof(model.Gender), "Изберете валиден пол.");
        }

        if (!Enum.IsDefined(model.Goal))
        {
            ModelState.AddModelError(nameof(model.Goal), "Изберете валидна цел.");
        }

        if (!ModelState.IsValid)
        {
            model.Bmi = _bmiCalculator.Calculate(model.Weight, model.Height);
            model.BmiCategory = _bmiCalculator.GetCategory(model.Bmi);
            return View(model);
        }

        user.FirstName = model.FirstName;
        user.LastName = model.LastName;
        user.DateOfBirth = model.DateOfBirth?.Date;
        user.Gender = model.Gender;
        user.Height = model.Height;
        user.Weight = model.Weight;
        user.Goal = model.Goal;

        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }

        TempData["SuccessMessage"] = "Профилът е обновен успешно.";
        return RedirectToAction(nameof(Edit));
    }
}
