using FitnessTracker.Data;
using FitnessTracker.Models.Entities;
using FitnessTracker.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FitnessTracker.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class ExercisesController : Controller
{
    private readonly ApplicationDbContext _context;

    public ExercisesController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var exercises = await _context.Exercises
            .AsNoTracking()
            .Include(e => e.MuscleGroup)
            .OrderBy(e => e.MuscleGroup.Name)
            .ThenBy(e => e.Name)
            .Select(e => new ExerciseListItemViewModel
            {
                Id = e.Id,
                Name = e.Name,
                Description = e.Description,
                MuscleGroupName = e.MuscleGroup.Name,
                Difficulty = e.Difficulty,
                CaloriesPerMinute = e.CaloriesPerMinute,
                ImageUrl = e.ImageUrl
            })
            .ToListAsync();

        return View(exercises);
    }

    public async Task<IActionResult> Create()
    {
        return View(new AdminExerciseFormViewModel { MuscleGroups = await GetMuscleGroupsAsync() });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AdminExerciseFormViewModel model)
    {
        await ValidateExerciseFormAsync(model);

        if (!ModelState.IsValid)
        {
            model.MuscleGroups = await GetMuscleGroupsAsync();
            return View(model);
        }

        _context.Exercises.Add(new Exercise
        {
            Name = model.Name,
            Description = model.Description,
            MuscleGroupId = model.MuscleGroupId,
            Difficulty = model.Difficulty,
            CaloriesPerMinute = model.CaloriesPerMinute,
            ImageUrl = model.ImageUrl,
            IsPublic = model.IsPublic
        });
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var exercise = await _context.Exercises.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id);
        if (exercise is null)
        {
            return NotFound();
        }

        return View(new AdminExerciseFormViewModel
        {
            Id = exercise.Id,
            Name = exercise.Name,
            Description = exercise.Description,
            MuscleGroupId = exercise.MuscleGroupId,
            Difficulty = exercise.Difficulty,
            CaloriesPerMinute = exercise.CaloriesPerMinute,
            ImageUrl = exercise.ImageUrl,
            IsPublic = exercise.IsPublic,
            MuscleGroups = await GetMuscleGroupsAsync()
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, AdminExerciseFormViewModel model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        await ValidateExerciseFormAsync(model);

        if (!ModelState.IsValid)
        {
            model.MuscleGroups = await GetMuscleGroupsAsync();
            return View(model);
        }

        var exercise = await _context.Exercises.FindAsync(id);
        if (exercise is null)
        {
            return NotFound();
        }

        exercise.Name = model.Name;
        exercise.Description = model.Description;
        exercise.MuscleGroupId = model.MuscleGroupId;
        exercise.Difficulty = model.Difficulty;
        exercise.CaloriesPerMinute = model.CaloriesPerMinute;
        exercise.ImageUrl = model.ImageUrl;
        exercise.IsPublic = model.IsPublic;

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var exercise = await _context.Exercises
            .AsNoTracking()
            .Include(e => e.MuscleGroup)
            .Where(e => e.Id == id)
            .Select(e => new ExerciseListItemViewModel
            {
                Id = e.Id,
                Name = e.Name,
                Description = e.Description,
                MuscleGroupName = e.MuscleGroup.Name,
                Difficulty = e.Difficulty,
                CaloriesPerMinute = e.CaloriesPerMinute,
                ImageUrl = e.ImageUrl
            })
            .FirstOrDefaultAsync();

        return exercise is null ? NotFound() : View(exercise);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var exercise = await _context.Exercises.FindAsync(id);
        if (exercise is null)
        {
            return NotFound();
        }

        var isUsed = await _context.WorkoutExercises.AnyAsync(we => we.ExerciseId == id)
            || await _context.WorkoutPlanExercises.AnyAsync(pe => pe.ExerciseId == id);
        if (isUsed)
        {
            ModelState.AddModelError(string.Empty, "Упражнението не може да бъде изтрито, защото се използва в тренировки или планове.");
            var model = await _context.Exercises
                .AsNoTracking()
                .Include(e => e.MuscleGroup)
                .Where(e => e.Id == id)
                .Select(e => new ExerciseListItemViewModel
                {
                    Id = e.Id,
                    Name = e.Name,
                    Description = e.Description,
                    MuscleGroupName = e.MuscleGroup.Name,
                    Difficulty = e.Difficulty,
                    CaloriesPerMinute = e.CaloriesPerMinute,
                    ImageUrl = e.ImageUrl
                })
                .FirstAsync();
            return View(model);
        }

        _context.Exercises.Remove(exercise);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private async Task<List<SelectListItem>> GetMuscleGroupsAsync()
    {
        return await _context.MuscleGroups
            .AsNoTracking()
            .OrderBy(g => g.Name)
            .Select(g => new SelectListItem(g.Name, g.Id.ToString()))
            .ToListAsync();
    }

    private async Task ValidateExerciseFormAsync(AdminExerciseFormViewModel model)
    {
        if (!Enum.IsDefined(model.Difficulty))
        {
            ModelState.AddModelError(nameof(model.Difficulty), "Изберете валидна трудност.");
        }

        var groupExists = await _context.MuscleGroups
            .AsNoTracking()
            .AnyAsync(g => g.Id == model.MuscleGroupId);
        if (!groupExists)
        {
            ModelState.AddModelError(nameof(model.MuscleGroupId), "Изберете валидна мускулна група.");
        }
    }
}
