using FitnessTracker.Data;
using FitnessTracker.Models.Entities;
using FitnessTracker.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FitnessTracker.Controllers;

[Authorize]
public class MealsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public MealsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index(DateTime? date)
    {
        var selectedDate = (date ?? DateTime.Today).Date;
        var nextDate = selectedDate.AddDays(1);
        var meals = await _context.Meals
            .AsNoTracking()
            .Where(m => m.UserId == CurrentUserId() && m.Date >= selectedDate && m.Date < nextDate)
            .OrderBy(m => m.MealType)
            .Select(m => new MealListItemViewModel
            {
                Id = m.Id,
                Date = m.Date,
                MealType = m.MealType,
                FoodName = m.FoodName,
                Calories = m.Calories,
                Protein = m.Protein,
                Carbs = m.Carbs,
                Fat = m.Fat
            })
            .ToListAsync();

        return View(new MealsIndexViewModel
        {
            Date = selectedDate,
            Meals = meals,
            TotalCalories = meals.Sum(m => m.Calories),
            TotalProtein = meals.Sum(m => m.Protein),
            TotalCarbs = meals.Sum(m => m.Carbs),
            TotalFat = meals.Sum(m => m.Fat)
        });
    }

    public IActionResult Create(DateTime? date)
    {
        return View(new MealFormViewModel { Date = (date ?? DateTime.Today).Date });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MealFormViewModel model)
    {
        ValidateMealForm(model);

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        _context.Meals.Add(new Meal
        {
            UserId = CurrentUserId(),
            Date = model.Date.Date,
            MealType = model.MealType,
            FoodName = model.FoodName,
            Calories = model.Calories,
            Protein = model.Protein,
            Carbs = model.Carbs,
            Fat = model.Fat
        });

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index), new { date = model.Date.ToString("yyyy-MM-dd") });
    }

    public async Task<IActionResult> Edit(int id)
    {
        var meal = await _context.Meals.AsNoTracking().FirstOrDefaultAsync(m => m.Id == id && m.UserId == CurrentUserId());
        if (meal is null)
        {
            return NotFound();
        }

        return View(new MealFormViewModel
        {
            Id = meal.Id,
            Date = meal.Date,
            MealType = meal.MealType,
            FoodName = meal.FoodName,
            Calories = meal.Calories,
            Protein = meal.Protein,
            Carbs = meal.Carbs,
            Fat = meal.Fat
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MealFormViewModel model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        ValidateMealForm(model);

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var meal = await _context.Meals.FirstOrDefaultAsync(m => m.Id == id && m.UserId == CurrentUserId());
        if (meal is null)
        {
            return NotFound();
        }

        meal.Date = model.Date.Date;
        meal.MealType = model.MealType;
        meal.FoodName = model.FoodName;
        meal.Calories = model.Calories;
        meal.Protein = model.Protein;
        meal.Carbs = model.Carbs;
        meal.Fat = model.Fat;

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index), new { date = model.Date.ToString("yyyy-MM-dd") });
    }

    public async Task<IActionResult> Delete(int id)
    {
        var meal = await _context.Meals.AsNoTracking().FirstOrDefaultAsync(m => m.Id == id && m.UserId == CurrentUserId());
        if (meal is null)
        {
            return NotFound();
        }

        return View(new MealListItemViewModel
        {
            Id = meal.Id,
            Date = meal.Date,
            MealType = meal.MealType,
            FoodName = meal.FoodName,
            Calories = meal.Calories,
            Protein = meal.Protein,
            Carbs = meal.Carbs,
            Fat = meal.Fat
        });
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var meal = await _context.Meals.FirstOrDefaultAsync(m => m.Id == id && m.UserId == CurrentUserId());
        if (meal is null)
        {
            return NotFound();
        }

        var date = meal.Date;
        _context.Meals.Remove(meal);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index), new { date = date.ToString("yyyy-MM-dd") });
    }

    private string CurrentUserId()
    {
        return _userManager.GetUserId(User) ?? throw new InvalidOperationException("Authenticated user id is missing.");
    }

    private void ValidateMealForm(MealFormViewModel model)
    {
        if (!Enum.IsDefined(model.MealType))
        {
            ModelState.AddModelError(nameof(model.MealType), "Изберете валиден тип хранене.");
        }
    }
}
