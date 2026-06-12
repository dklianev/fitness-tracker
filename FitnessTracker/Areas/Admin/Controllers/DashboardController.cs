using FitnessTracker.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FitnessTracker.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class DashboardController : Controller
{
    private readonly IStatsService _statsService;

    public DashboardController(IStatsService statsService)
    {
        _statsService = statsService;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _statsService.GetAdminStatsAsync());
    }
}
