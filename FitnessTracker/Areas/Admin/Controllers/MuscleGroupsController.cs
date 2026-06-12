using FitnessTracker.Data;
using FitnessTracker.Models.Entities;
using FitnessTracker.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FitnessTracker.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class MuscleGroupsController : Controller
{
    private readonly ApplicationDbContext _context;

    public MuscleGroupsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var groups = await _context.MuscleGroups
            .AsNoTracking()
            .OrderBy(g => g.Name)
            .Select(g => new MuscleGroupListItemViewModel
            {
                Id = g.Id,
                Name = g.Name,
                Description = g.Description,
                ExercisesCount = g.Exercises.Count
            })
            .ToListAsync();

        return View(groups);
    }

    public IActionResult Create()
    {
        return View(new MuscleGroupFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MuscleGroupFormViewModel model)
    {
        if (await _context.MuscleGroups.AnyAsync(g => g.Name == model.Name))
        {
            ModelState.AddModelError(nameof(model.Name), "Вече има мускулна група с това име.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        _context.MuscleGroups.Add(new MuscleGroup { Name = model.Name, Description = model.Description });
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var group = await _context.MuscleGroups.AsNoTracking().FirstOrDefaultAsync(g => g.Id == id);
        return group is null ? NotFound() : View(new MuscleGroupFormViewModel { Id = group.Id, Name = group.Name, Description = group.Description });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MuscleGroupFormViewModel model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (await _context.MuscleGroups.AnyAsync(g => g.Name == model.Name && g.Id != id))
        {
            ModelState.AddModelError(nameof(model.Name), "Вече има мускулна група с това име.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var group = await _context.MuscleGroups.FindAsync(id);
        if (group is null)
        {
            return NotFound();
        }

        group.Name = model.Name;
        group.Description = model.Description;
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var group = await _context.MuscleGroups
            .AsNoTracking()
            .Select(g => new MuscleGroupListItemViewModel
            {
                Id = g.Id,
                Name = g.Name,
                Description = g.Description,
                ExercisesCount = g.Exercises.Count
            })
            .FirstOrDefaultAsync(g => g.Id == id);

        return group is null ? NotFound() : View(group);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var group = await _context.MuscleGroups.Include(g => g.Exercises).FirstOrDefaultAsync(g => g.Id == id);
        if (group is null)
        {
            return NotFound();
        }

        if (group.Exercises.Count > 0)
        {
            ModelState.AddModelError(string.Empty, "Групата не може да бъде изтрита, защото има упражнения към нея.");
            return View(new MuscleGroupListItemViewModel
            {
                Id = group.Id,
                Name = group.Name,
                Description = group.Description,
                ExercisesCount = group.Exercises.Count
            });
        }

        _context.MuscleGroups.Remove(group);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
