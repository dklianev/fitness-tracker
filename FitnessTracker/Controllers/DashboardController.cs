using FitnessTracker.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using FitnessTracker.Models.Entities;

namespace FitnessTracker.Controllers;

[Authorize]
public class DashboardController : Controller
{
    private readonly IStatsService _statsService;
    private readonly UserManager<ApplicationUser> _userManager;

    public DashboardController(IStatsService statsService, UserManager<ApplicationUser> userManager)
    {
        _statsService = statsService;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var userId = _userManager.GetUserId(User);
        if (userId is null)
        {
            return Challenge();
        }

        var model = await _statsService.GetDashboardAsync(userId);
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Charts()
    {
        var userId = _userManager.GetUserId(User);
        if (userId is null)
        {
            return Unauthorized();
        }

        return Json(await _statsService.GetDashboardChartsAsync(userId));
    }
}
