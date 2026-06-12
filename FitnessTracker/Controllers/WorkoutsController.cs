using FitnessTracker.Data;
using FitnessTracker.Models.Entities;
using FitnessTracker.Models.ViewModels;
using FitnessTracker.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FitnessTracker.Controllers;

[Authorize]
public class WorkoutsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly ICalorieCalculator _calorieCalculator;
    private readonly UserManager<ApplicationUser> _userManager;

    public WorkoutsController(ApplicationDbContext context, ICalorieCalculator calorieCalculator, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _calorieCalculator = calorieCalculator;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var userId = CurrentUserId();
        var rows = await _context.Workouts
            .AsNoTracking()
            .Where(w => w.UserId == userId)
            .Include(w => w.WorkoutExercises)
            .ThenInclude(we => we.Exercise)
            .OrderByDescending(w => w.Date)
            .ToListAsync();

        var workouts = rows.Select(w => new WorkoutListItemViewModel
            {
                Id = w.Id,
                Date = w.Date,
                DurationMinutes = w.DurationMinutes,
                TotalCalories = w.TotalCalories,
                ExercisesSummary = string.Join(", ", w.WorkoutExercises.Select(we => we.Exercise.Name))
            })
            .ToList();

        return View(new WorkoutsIndexViewModel { Workouts = workouts });
    }

    public async Task<IActionResult> Details(int id)
    {
        var model = await GetWorkoutDetailsAsync(id);
        return model is null ? NotFound() : View(model);
    }

    public async Task<IActionResult> Create()
    {
        var model = new WorkoutFormViewModel
        {
            ExerciseOptions = await GetExerciseOptionsAsync()
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(WorkoutFormViewModel model)
    {
        var selected = SelectedExercises(model).ToList();
        if (selected.Count == 0)
        {
            ModelState.AddModelError(string.Empty, "Добавете поне едно упражнение към тренировката.");
        }

        await ValidateSelectedExercisesAsync(model);

        if (!ModelState.IsValid)
        {
            model.ExerciseOptions = await GetExerciseOptionsAsync();
            NormalizeRows(model);
            return View(model);
        }

        var workout = new Workout
        {
            UserId = CurrentUserId(),
            Date = model.Date.Date,
            DurationMinutes = model.DurationMinutes,
            Notes = model.Notes,
            WorkoutExercises = selected.Select(e => new WorkoutExercise
            {
                ExerciseId = e.ExerciseId!.Value,
                Sets = e.Sets,
                Reps = e.Reps,
                Weight = e.Weight,
                DurationMinutes = e.DurationMinutes
            }).ToList()
        };

        workout.TotalCalories = await _calorieCalculator.CalculateWorkoutCaloriesAsync(
            selected.Select(e => new WorkoutExerciseCalorieInput { ExerciseId = e.ExerciseId!.Value, DurationMinutes = e.DurationMinutes }),
            model.DurationMinutes);

        _context.Workouts.Add(workout);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var workout = await _context.Workouts
            .AsNoTracking()
            .Include(w => w.WorkoutExercises)
            .FirstOrDefaultAsync(w => w.Id == id && w.UserId == CurrentUserId());

        if (workout is null)
        {
            return NotFound();
        }

        var model = new WorkoutFormViewModel
        {
            Id = workout.Id,
            Date = workout.Date,
            DurationMinutes = workout.DurationMinutes,
            Notes = workout.Notes,
            Exercises = workout.WorkoutExercises.Select(we => new WorkoutExerciseInputViewModel
            {
                ExerciseId = we.ExerciseId,
                Sets = we.Sets,
                Reps = we.Reps,
                Weight = we.Weight,
                DurationMinutes = we.DurationMinutes
            }).ToList(),
            ExerciseOptions = await GetExerciseOptionsAsync()
        };
        NormalizeRows(model);

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, WorkoutFormViewModel model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        var selected = SelectedExercises(model).ToList();
        if (selected.Count == 0)
        {
            ModelState.AddModelError(string.Empty, "Добавете поне едно упражнение към тренировката.");
        }

        await ValidateSelectedExercisesAsync(model);

        if (!ModelState.IsValid)
        {
            model.ExerciseOptions = await GetExerciseOptionsAsync();
            NormalizeRows(model);
            return View(model);
        }

        var workout = await _context.Workouts
            .Include(w => w.WorkoutExercises)
            .FirstOrDefaultAsync(w => w.Id == id && w.UserId == CurrentUserId());

        if (workout is null)
        {
            return NotFound();
        }

        workout.Date = model.Date.Date;
        workout.DurationMinutes = model.DurationMinutes;
        workout.Notes = model.Notes;
        workout.TotalCalories = await _calorieCalculator.CalculateWorkoutCaloriesAsync(
            selected.Select(e => new WorkoutExerciseCalorieInput { ExerciseId = e.ExerciseId!.Value, DurationMinutes = e.DurationMinutes }),
            model.DurationMinutes);

        _context.WorkoutExercises.RemoveRange(workout.WorkoutExercises);
        workout.WorkoutExercises = selected.Select(e => new WorkoutExercise
        {
            WorkoutId = workout.Id,
            ExerciseId = e.ExerciseId!.Value,
            Sets = e.Sets,
            Reps = e.Reps,
            Weight = e.Weight,
            DurationMinutes = e.DurationMinutes
        }).ToList();

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var model = await GetWorkoutDetailsAsync(id);
        return model is null ? NotFound() : View(model);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var workout = await _context.Workouts.FirstOrDefaultAsync(w => w.Id == id && w.UserId == CurrentUserId());
        if (workout is null)
        {
            return NotFound();
        }

        _context.Workouts.Remove(workout);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    private string CurrentUserId()
    {
        return _userManager.GetUserId(User) ?? throw new InvalidOperationException("Authenticated user id is missing.");
    }

    private async Task<WorkoutDetailsViewModel?> GetWorkoutDetailsAsync(int id)
    {
        return await _context.Workouts
            .AsNoTracking()
            .Where(w => w.Id == id && w.UserId == CurrentUserId())
            .Select(w => new WorkoutDetailsViewModel
            {
                Id = w.Id,
                Date = w.Date,
                DurationMinutes = w.DurationMinutes,
                Notes = w.Notes,
                TotalCalories = w.TotalCalories,
                Exercises = w.WorkoutExercises
                    .OrderBy(we => we.Id)
                    .Select(we => new WorkoutExerciseDetailsViewModel
                    {
                        ExerciseName = we.Exercise.Name,
                        Sets = we.Sets,
                        Reps = we.Reps,
                        Weight = we.Weight,
                        DurationMinutes = we.DurationMinutes
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync();
    }

    private async Task<List<SelectListItem>> GetExerciseOptionsAsync()
    {
        var options = await _context.Exercises
            .AsNoTracking()
            .Where(e => e.IsPublic)
            .OrderBy(e => e.Name)
            .Select(e => new SelectListItem(e.Name, e.Id.ToString()))
            .ToListAsync();

        options.Insert(0, new SelectListItem("Изберете упражнение", string.Empty));
        return options;
    }

    private static IEnumerable<WorkoutExerciseInputViewModel> SelectedExercises(WorkoutFormViewModel model)
    {
        return model.Exercises.Where(e => e.ExerciseId.HasValue);
    }

    private async Task ValidateSelectedExercisesAsync(WorkoutFormViewModel model)
    {
        var selectedIds = model.Exercises
            .Where(e => e.ExerciseId.HasValue)
            .Select(e => e.ExerciseId!.Value)
            .Distinct()
            .ToList();

        if (selectedIds.Count == 0)
        {
            return;
        }

        var publicExerciseIds = await _context.Exercises
            .AsNoTracking()
            .Where(e => e.IsPublic && selectedIds.Contains(e.Id))
            .Select(e => e.Id)
            .ToListAsync();

        var invalidIds = selectedIds.Except(publicExerciseIds).ToHashSet();
        if (invalidIds.Count == 0)
        {
            return;
        }

        for (var i = 0; i < model.Exercises.Count; i++)
        {
            var exerciseId = model.Exercises[i].ExerciseId;
            if (exerciseId.HasValue && invalidIds.Contains(exerciseId.Value))
            {
                ModelState.AddModelError($"Exercises[{i}].ExerciseId", "Изберете валидно публично упражнение.");
            }
        }
    }

    private static void NormalizeRows(WorkoutFormViewModel model)
    {
        while (model.Exercises.Count < 5)
        {
            model.Exercises.Add(new WorkoutExerciseInputViewModel());
        }
    }
}
