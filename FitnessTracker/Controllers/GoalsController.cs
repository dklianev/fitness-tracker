using FitnessTracker.Data;
using FitnessTracker.Models.Entities;
using FitnessTracker.Models.Enums;
using FitnessTracker.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FitnessTracker.Controllers;

[Authorize]
public class GoalsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public GoalsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var userId = CurrentUserId();
        var goals = await _context.Goals
            .AsNoTracking()
            .Where(g => g.UserId == userId)
            .OrderBy(g => g.IsAchieved)
            .ThenBy(g => g.TargetDate)
            .ToListAsync();

        var items = new List<GoalListItemViewModel>();
        foreach (var goal in goals)
        {
            items.Add(new GoalListItemViewModel
            {
                Id = goal.Id,
                GoalType = goal.GoalType,
                TargetValue = goal.TargetValue,
                StartDate = goal.StartDate,
                TargetDate = goal.TargetDate,
                IsAchieved = goal.IsAchieved,
                ProgressPercent = await CalculateProgressAsync(goal)
            });
        }

        var model = new GoalsIndexViewModel { Goals = items };

        return View(model);
    }

    public IActionResult Create()
    {
        return View(new GoalFormViewModel { StartDate = DateTime.Today });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(GoalFormViewModel model)
    {
        ValidateGoalForm(model);
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        _context.Goals.Add(new Goal
        {
            UserId = CurrentUserId(),
            GoalType = model.GoalType,
            TargetValue = model.TargetValue,
            StartDate = model.StartDate.Date,
            TargetDate = model.TargetDate?.Date,
            IsAchieved = model.IsAchieved
        });

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var goal = await _context.Goals.AsNoTracking().FirstOrDefaultAsync(g => g.Id == id && g.UserId == CurrentUserId());
        if (goal is null)
        {
            return NotFound();
        }

        return View(new GoalFormViewModel
        {
            Id = goal.Id,
            GoalType = goal.GoalType,
            TargetValue = goal.TargetValue,
            StartDate = goal.StartDate,
            TargetDate = goal.TargetDate,
            IsAchieved = goal.IsAchieved
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, GoalFormViewModel model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        ValidateGoalForm(model);
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var goal = await _context.Goals.FirstOrDefaultAsync(g => g.Id == id && g.UserId == CurrentUserId());
        if (goal is null)
        {
            return NotFound();
        }

        goal.GoalType = model.GoalType;
        goal.TargetValue = model.TargetValue;
        goal.StartDate = model.StartDate.Date;
        goal.TargetDate = model.TargetDate?.Date;
        goal.IsAchieved = model.IsAchieved;

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var goal = await _context.Goals.AsNoTracking().FirstOrDefaultAsync(g => g.Id == id && g.UserId == CurrentUserId());
        if (goal is null)
        {
            return NotFound();
        }

        return View(new GoalListItemViewModel
        {
            Id = goal.Id,
            GoalType = goal.GoalType,
            TargetValue = goal.TargetValue,
            StartDate = goal.StartDate,
            TargetDate = goal.TargetDate,
            IsAchieved = goal.IsAchieved,
            ProgressPercent = await CalculateProgressAsync(goal)
        });
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var goal = await _context.Goals.FirstOrDefaultAsync(g => g.Id == id && g.UserId == CurrentUserId());
        if (goal is null)
        {
            return NotFound();
        }

        _context.Goals.Remove(goal);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private async Task<decimal> CalculateProgressAsync(Goal goal)
    {
        if (goal.IsAchieved)
        {
            return 100;
        }

        if (goal.GoalType == GoalType.WorkoutFrequency)
        {
            var from = DateTime.Today.AddDays(-6);
            var workouts = await _context.Workouts.CountAsync(w => w.UserId == goal.UserId && w.Date >= from);
            return goal.TargetValue <= 0 ? 0 : Math.Min(100, Math.Round(workouts / goal.TargetValue * 100, 0));
        }

        var startWeight = await _context.WeightLogs
            .Where(w => w.UserId == goal.UserId && w.Date >= goal.StartDate)
            .OrderBy(w => w.Date)
            .Select(w => (decimal?)w.Weight)
            .FirstOrDefaultAsync();

        var currentWeight = await _context.WeightLogs
            .Where(w => w.UserId == goal.UserId)
            .OrderByDescending(w => w.Date)
            .Select(w => (decimal?)w.Weight)
            .FirstOrDefaultAsync();

        if (startWeight is null || currentWeight is null || startWeight == goal.TargetValue)
        {
            return 0;
        }

        var progress = goal.GoalType == GoalType.WeightLoss
            ? (startWeight.Value - currentWeight.Value) / (startWeight.Value - goal.TargetValue) * 100
            : (currentWeight.Value - startWeight.Value) / (goal.TargetValue - startWeight.Value) * 100;

        return Math.Clamp(Math.Round(progress, 0), 0, 100);
    }

    private void ValidateGoalForm(GoalFormViewModel model)
    {
        if (!Enum.IsDefined(model.GoalType))
        {
            ModelState.AddModelError(nameof(model.GoalType), "Изберете валиден тип цел.");
        }

        if (model.TargetDate.HasValue && model.TargetDate.Value.Date < model.StartDate.Date)
        {
            ModelState.AddModelError(nameof(model.TargetDate), "Крайната дата трябва да е след началната дата.");
        }
    }

    private string CurrentUserId()
    {
        return _userManager.GetUserId(User) ?? throw new InvalidOperationException("Authenticated user id is missing.");
    }
}
