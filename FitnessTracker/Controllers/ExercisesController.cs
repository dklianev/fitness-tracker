using FitnessTracker.Data;
using FitnessTracker.Models.Enums;
using FitnessTracker.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FitnessTracker.Controllers;

[AllowAnonymous]
public class ExercisesController : Controller
{
    private readonly ApplicationDbContext _context;

    public ExercisesController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(int? muscleGroupId, Difficulty? difficulty, string? search)
    {
        var query = _context.Exercises
            .AsNoTracking()
            .Include(e => e.MuscleGroup)
            .Where(e => e.IsPublic);

        if (muscleGroupId.HasValue)
        {
            query = query.Where(e => e.MuscleGroupId == muscleGroupId.Value);
        }

        if (difficulty.HasValue)
        {
            query = query.Where(e => e.Difficulty == difficulty.Value);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(e => e.Name.Contains(search) || e.Description.Contains(search));
        }

        var model = new ExercisesIndexViewModel
        {
            MuscleGroupId = muscleGroupId,
            Difficulty = difficulty,
            Search = search,
            MuscleGroups = await GetMuscleGroupsAsync(),
            Exercises = await query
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
                .ToListAsync()
        };

        return View(model);
    }

    public async Task<IActionResult> Details(int id)
    {
        var exercise = await _context.Exercises
            .AsNoTracking()
            .Include(e => e.MuscleGroup)
            .Where(e => e.IsPublic && e.Id == id)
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

    private async Task<List<SelectListItem>> GetMuscleGroupsAsync()
    {
        var items = await _context.MuscleGroups
            .AsNoTracking()
            .OrderBy(g => g.Name)
            .Select(g => new SelectListItem(g.Name, g.Id.ToString()))
            .ToListAsync();

        items.Insert(0, new SelectListItem("Всички групи", string.Empty));
        return items;
    }
}
