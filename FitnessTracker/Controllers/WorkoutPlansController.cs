using FitnessTracker.Data;
using FitnessTracker.Models.Entities;
using FitnessTracker.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FitnessTracker.Controllers;

[Authorize]
public class WorkoutPlansController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public WorkoutPlansController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var plans = await _context.WorkoutPlans
            .AsNoTracking()
            .Where(p => p.UserId == CurrentUserId())
            .Include(p => p.WorkoutPlanExercises)
            .OrderByDescending(p => p.CreatedAt)
            .Select(p => new WorkoutPlanListItemViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                CreatedAt = p.CreatedAt,
                ExerciseCount = p.WorkoutPlanExercises.Count
            })
            .ToListAsync();

        return View(new WorkoutPlansIndexViewModel { Plans = plans });
    }

    public async Task<IActionResult> Details(int id)
    {
        var plan = await _context.WorkoutPlans
            .AsNoTracking()
            .Where(p => p.Id == id && p.UserId == CurrentUserId())
            .Select(p => new WorkoutPlanDetailsViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Exercises = p.WorkoutPlanExercises
                    .OrderBy(pe => pe.DayOfWeek)
                    .ThenBy(pe => pe.Id)
                    .Select(pe => new WorkoutPlanExerciseDetailsViewModel
                    {
                        ExerciseName = pe.Exercise.Name,
                        DayOfWeek = pe.DayOfWeek,
                        Sets = pe.Sets,
                        Reps = pe.Reps
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync();

        return plan is null ? NotFound() : View(plan);
    }

    public async Task<IActionResult> Create()
    {
        return View(new WorkoutPlanFormViewModel { ExerciseOptions = await GetExerciseOptionsAsync() });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(WorkoutPlanFormViewModel model)
    {
        var selected = SelectedExercises(model).ToList();
        if (selected.Count == 0)
        {
            ModelState.AddModelError(string.Empty, "Добавете поне едно упражнение към плана.");
        }

        await ValidateSelectedExercisesAsync(model);

        if (!ModelState.IsValid)
        {
            model.ExerciseOptions = await GetExerciseOptionsAsync();
            NormalizeRows(model);
            return View(model);
        }

        _context.WorkoutPlans.Add(new WorkoutPlan
        {
            UserId = CurrentUserId(),
            Name = model.Name,
            Description = model.Description,
            CreatedAt = DateTime.UtcNow,
            WorkoutPlanExercises = selected.Select(e => new WorkoutPlanExercise
            {
                ExerciseId = e.ExerciseId!.Value,
                DayOfWeek = e.DayOfWeek,
                Sets = e.Sets,
                Reps = e.Reps
            }).ToList()
        });

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var plan = await _context.WorkoutPlans
            .AsNoTracking()
            .Include(p => p.WorkoutPlanExercises)
            .FirstOrDefaultAsync(p => p.Id == id && p.UserId == CurrentUserId());

        if (plan is null)
        {
            return NotFound();
        }

        var model = new WorkoutPlanFormViewModel
        {
            Id = plan.Id,
            Name = plan.Name,
            Description = plan.Description,
            Exercises = plan.WorkoutPlanExercises.Select(pe => new WorkoutPlanExerciseInputViewModel
            {
                ExerciseId = pe.ExerciseId,
                DayOfWeek = pe.DayOfWeek,
                Sets = pe.Sets,
                Reps = pe.Reps
            }).ToList(),
            ExerciseOptions = await GetExerciseOptionsAsync()
        };
        NormalizeRows(model);

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, WorkoutPlanFormViewModel model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        var selected = SelectedExercises(model).ToList();
        if (selected.Count == 0)
        {
            ModelState.AddModelError(string.Empty, "Добавете поне едно упражнение към плана.");
        }

        await ValidateSelectedExercisesAsync(model);

        if (!ModelState.IsValid)
        {
            model.ExerciseOptions = await GetExerciseOptionsAsync();
            NormalizeRows(model);
            return View(model);
        }

        var plan = await _context.WorkoutPlans
            .Include(p => p.WorkoutPlanExercises)
            .FirstOrDefaultAsync(p => p.Id == id && p.UserId == CurrentUserId());

        if (plan is null)
        {
            return NotFound();
        }

        plan.Name = model.Name;
        plan.Description = model.Description;
        _context.WorkoutPlanExercises.RemoveRange(plan.WorkoutPlanExercises);
        plan.WorkoutPlanExercises = selected.Select(e => new WorkoutPlanExercise
        {
            WorkoutPlanId = plan.Id,
            ExerciseId = e.ExerciseId!.Value,
            DayOfWeek = e.DayOfWeek,
            Sets = e.Sets,
            Reps = e.Reps
        }).ToList();

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var plan = await _context.WorkoutPlans
            .AsNoTracking()
            .Where(p => p.Id == id && p.UserId == CurrentUserId())
            .Select(p => new WorkoutPlanListItemViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                CreatedAt = p.CreatedAt,
                ExerciseCount = p.WorkoutPlanExercises.Count
            })
            .FirstOrDefaultAsync();

        return plan is null ? NotFound() : View(plan);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var plan = await _context.WorkoutPlans.FirstOrDefaultAsync(p => p.Id == id && p.UserId == CurrentUserId());
        if (plan is null)
        {
            return NotFound();
        }

        _context.WorkoutPlans.Remove(plan);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private string CurrentUserId()
    {
        return _userManager.GetUserId(User) ?? throw new InvalidOperationException("Authenticated user id is missing.");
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

    private static IEnumerable<WorkoutPlanExerciseInputViewModel> SelectedExercises(WorkoutPlanFormViewModel model)
    {
        return model.Exercises.Where(e => e.ExerciseId.HasValue);
    }

    private async Task ValidateSelectedExercisesAsync(WorkoutPlanFormViewModel model)
    {
        var selectedIds = model.Exercises
            .Where(e => e.ExerciseId.HasValue)
            .Select(e => e.ExerciseId!.Value)
            .Distinct()
            .ToList();

        var invalidIds = new HashSet<int>();
        if (selectedIds.Count > 0)
        {
            var publicExerciseIds = await _context.Exercises
                .AsNoTracking()
                .Where(e => e.IsPublic && selectedIds.Contains(e.Id))
                .Select(e => e.Id)
                .ToListAsync();

            invalidIds = selectedIds.Except(publicExerciseIds).ToHashSet();
        }

        for (var i = 0; i < model.Exercises.Count; i++)
        {
            var exerciseId = model.Exercises[i].ExerciseId;
            if (exerciseId.HasValue && !Enum.IsDefined(model.Exercises[i].DayOfWeek))
            {
                ModelState.AddModelError($"Exercises[{i}].DayOfWeek", "Изберете валиден ден от седмицата.");
            }

            if (exerciseId.HasValue && invalidIds.Contains(exerciseId.Value))
            {
                ModelState.AddModelError($"Exercises[{i}].ExerciseId", "Изберете валидно публично упражнение.");
            }
        }
    }

    private static void NormalizeRows(WorkoutPlanFormViewModel model)
    {
        while (model.Exercises.Count < 7)
        {
            model.Exercises.Add(new WorkoutPlanExerciseInputViewModel());
        }
    }
}
