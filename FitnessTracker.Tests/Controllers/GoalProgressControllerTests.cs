using FitnessTracker.Controllers;
using FitnessTracker.Data;
using FitnessTracker.Models.Entities;
using FitnessTracker.Models.Enums;
using FitnessTracker.Models.ViewModels;
using FitnessTracker.Tests.TestSupport;
using Microsoft.AspNetCore.Mvc;

namespace FitnessTracker.Tests.Controllers;

public class GoalProgressControllerTests
{
    [Fact]
    public async Task Index_CalculatesWeightLossProgress_FromStartAndCurrentWeight()
    {
        await using var database = new SqliteTestDatabase();
        await using var context = await database.CreateContextAsync();
        await SeedUsersAsync(context);
        context.Goals.Add(new Goal
        {
            UserId = "user-1",
            GoalType = GoalType.WeightLoss,
            TargetValue = 80m,
            StartDate = DateTime.Today.AddDays(-7)
        });
        context.WeightLogs.AddRange(
            new WeightLog { UserId = "user-1", Date = DateTime.Today.AddDays(-7), Weight = 100m },
            new WeightLog { UserId = "user-1", Date = DateTime.Today, Weight = 90m });
        await context.SaveChangesAsync();
        using var userManager = ControllerTestHelpers.CreateUserManager(context);
        var controller = new GoalsController(context, userManager);
        ControllerTestHelpers.SetCurrentUser(controller, "user-1");

        var result = await controller.Index();

        var goal = GetSingleGoal(result);
        Assert.Equal(50m, goal.ProgressPercent);
    }

    [Fact]
    public async Task Index_CalculatesWeightGainProgress_FromStartAndCurrentWeight()
    {
        await using var database = new SqliteTestDatabase();
        await using var context = await database.CreateContextAsync();
        await SeedUsersAsync(context);
        context.Goals.Add(new Goal
        {
            UserId = "user-1",
            GoalType = GoalType.WeightGain,
            TargetValue = 80m,
            StartDate = DateTime.Today.AddDays(-7)
        });
        context.WeightLogs.AddRange(
            new WeightLog { UserId = "user-1", Date = DateTime.Today.AddDays(-7), Weight = 70m },
            new WeightLog { UserId = "user-1", Date = DateTime.Today, Weight = 75m });
        await context.SaveChangesAsync();
        using var userManager = ControllerTestHelpers.CreateUserManager(context);
        var controller = new GoalsController(context, userManager);
        ControllerTestHelpers.SetCurrentUser(controller, "user-1");

        var result = await controller.Index();

        var goal = GetSingleGoal(result);
        Assert.Equal(50m, goal.ProgressPercent);
    }

    [Fact]
    public async Task Index_CalculatesWorkoutFrequencyProgress_FromRecentWorkouts()
    {
        await using var database = new SqliteTestDatabase();
        await using var context = await database.CreateContextAsync();
        await SeedUsersAsync(context);
        context.Goals.Add(new Goal
        {
            UserId = "user-1",
            GoalType = GoalType.WorkoutFrequency,
            TargetValue = 4m,
            StartDate = DateTime.Today.AddDays(-7)
        });
        context.Workouts.AddRange(
            new Workout { UserId = "user-1", Date = DateTime.Today.AddDays(-1), DurationMinutes = 30, TotalCalories = 120m },
            new Workout { UserId = "user-1", Date = DateTime.Today, DurationMinutes = 40, TotalCalories = 160m },
            new Workout { UserId = "user-1", Date = DateTime.Today.AddDays(-10), DurationMinutes = 20, TotalCalories = 80m },
            new Workout { UserId = "user-2", Date = DateTime.Today, DurationMinutes = 99, TotalCalories = 999m });
        await context.SaveChangesAsync();
        using var userManager = ControllerTestHelpers.CreateUserManager(context);
        var controller = new GoalsController(context, userManager);
        ControllerTestHelpers.SetCurrentUser(controller, "user-1");

        var result = await controller.Index();

        var goal = GetSingleGoal(result);
        Assert.Equal(50m, goal.ProgressPercent);
    }

    private static GoalListItemViewModel GetSingleGoal(IActionResult result)
    {
        var viewResult = Assert.IsType<ViewResult>(result);
        var model = Assert.IsType<GoalsIndexViewModel>(viewResult.Model);
        return Assert.Single(model.Goals);
    }

    private static async Task SeedUsersAsync(ApplicationDbContext context)
    {
        context.Users.AddRange(
            new ApplicationUser
            {
                Id = "user-1",
                UserName = "user1@fitness.local",
                Email = "user1@fitness.local"
            },
            new ApplicationUser
            {
                Id = "user-2",
                UserName = "user2@fitness.local",
                Email = "user2@fitness.local"
            });
        await context.SaveChangesAsync();
    }
}
