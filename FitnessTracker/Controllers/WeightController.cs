using FitnessTracker.Data;
using FitnessTracker.Models.Entities;
using FitnessTracker.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FitnessTracker.Controllers;

[Authorize]
public class WeightController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public WeightController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var entries = await _context.WeightLogs
            .AsNoTracking()
            .Where(w => w.UserId == CurrentUserId())
            .OrderByDescending(w => w.Date)
            .Select(w => new WeightListItemViewModel { Id = w.Id, Date = w.Date, Weight = w.Weight })
            .ToListAsync();

        return View(new WeightIndexViewModel { Entries = entries });
    }

    [HttpGet]
    public async Task<IActionResult> Chart()
    {
        var entries = await _context.WeightLogs
            .AsNoTracking()
            .Where(w => w.UserId == CurrentUserId())
            .OrderBy(w => w.Date)
            .ToListAsync();

        return Json(entries.Select(w => new { label = w.Date.ToString("dd.MM"), value = w.Weight }));
    }

    public IActionResult Create()
    {
        return View(new WeightFormViewModel { Date = DateTime.Today });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(WeightFormViewModel model)
    {
        var userId = CurrentUserId();
        if (await _context.WeightLogs.AnyAsync(w => w.UserId == userId && w.Date == model.Date.Date))
        {
            ModelState.AddModelError(nameof(model.Date), "Вече има запис за тази дата.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        _context.WeightLogs.Add(new WeightLog { UserId = userId, Date = model.Date.Date, Weight = model.Weight });
        await _context.SaveChangesAsync();
        await SyncUserCurrentWeightAsync(userId);

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var entry = await _context.WeightLogs.AsNoTracking().FirstOrDefaultAsync(w => w.Id == id && w.UserId == CurrentUserId());
        if (entry is null)
        {
            return NotFound();
        }

        return View(new WeightFormViewModel { Id = entry.Id, Date = entry.Date, Weight = entry.Weight });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, WeightFormViewModel model)
    {
        var userId = CurrentUserId();
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (await _context.WeightLogs.AnyAsync(w => w.UserId == userId && w.Date == model.Date.Date && w.Id != id))
        {
            ModelState.AddModelError(nameof(model.Date), "Вече има запис за тази дата.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var entry = await _context.WeightLogs.FirstOrDefaultAsync(w => w.Id == id && w.UserId == userId);
        if (entry is null)
        {
            return NotFound();
        }

        entry.Date = model.Date.Date;
        entry.Weight = model.Weight;
        await _context.SaveChangesAsync();
        await SyncUserCurrentWeightAsync(userId);

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var entry = await _context.WeightLogs.AsNoTracking().FirstOrDefaultAsync(w => w.Id == id && w.UserId == CurrentUserId());
        return entry is null ? NotFound() : View(new WeightListItemViewModel { Id = entry.Id, Date = entry.Date, Weight = entry.Weight });
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var userId = CurrentUserId();
        var entry = await _context.WeightLogs.FirstOrDefaultAsync(w => w.Id == id && w.UserId == userId);
        if (entry is null)
        {
            return NotFound();
        }

        _context.WeightLogs.Remove(entry);
        await _context.SaveChangesAsync();
        await SyncUserCurrentWeightAsync(userId);

        return RedirectToAction(nameof(Index));
    }

    private string CurrentUserId()
    {
        return _userManager.GetUserId(User) ?? throw new InvalidOperationException("Authenticated user id is missing.");
    }

    private async Task SyncUserCurrentWeightAsync(string userId)
    {
        var latestWeight = await _context.WeightLogs
            .AsNoTracking()
            .Where(w => w.UserId == userId)
            .OrderByDescending(w => w.Date)
            .ThenByDescending(w => w.Id)
            .Select(w => (decimal?)w.Weight)
            .FirstOrDefaultAsync();

        var user = await _userManager.FindByIdAsync(userId);
        if (user is null)
        {
            return;
        }

        user.Weight = latestWeight;
        await _userManager.UpdateAsync(user);
    }
}
