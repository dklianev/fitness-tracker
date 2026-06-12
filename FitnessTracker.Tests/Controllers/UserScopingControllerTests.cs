using FitnessTracker.Controllers;
using FitnessTracker.Models.Entities;
using FitnessTracker.Models.Enums;
using FitnessTracker.Models.ViewModels;
using FitnessTracker.Tests.TestSupport;
using Microsoft.AspNetCore.Mvc;

namespace FitnessTracker.Tests.Controllers;

public class UserScopingControllerTests
{
    [Fact]
    public async Task MealsEdit_ReturnsNotFound_ForAnotherUsersMeal()
    {
        await using var database = new SqliteTestDatabase();
        await using var context = await database.CreateContextAsync();
        await SeedUsersAsync(context);
        var otherUsersMeal = new Meal
        {
            UserId = "user-2",
            Date = DateTime.Today,
            MealType = MealType.Lunch,
            FoodName = "Private meal",
            Calories = 500,
            Protein = 20,
            Carbs = 40,
            Fat = 15
        };
        context.Meals.Add(otherUsersMeal);
        await context.SaveChangesAsync();
        using var userManager = ControllerTestHelpers.CreateUserManager(context);
        var controller = new MealsController(context, userManager);
        ControllerTestHelpers.SetCurrentUser(controller, "user-1");

        var result = await controller.Edit(otherUsersMeal.Id);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task MealsIndex_ReturnsOnlyCurrentUsersMeals()
    {
        await using var database = new SqliteTestDatabase();
        await using var context = await database.CreateContextAsync();
        await SeedUsersAsync(context);
        context.Meals.AddRange(
            new Meal
            {
                UserId = "user-1",
                Date = DateTime.Today,
                MealType = MealType.Breakfast,
                FoodName = "Visible meal",
                Calories = 300,
                Protein = 15,
                Carbs = 35,
                Fat = 8
            },
            new Meal
            {
                UserId = "user-2",
                Date = DateTime.Today,
                MealType = MealType.Breakfast,
                FoodName = "Hidden meal",
                Calories = 900,
                Protein = 1,
                Carbs = 1,
                Fat = 1
            });
        await context.SaveChangesAsync();
        using var userManager = ControllerTestHelpers.CreateUserManager(context);
        var controller = new MealsController(context, userManager);
        ControllerTestHelpers.SetCurrentUser(controller, "user-1");

        var result = await controller.Index(DateTime.Today);

        var viewResult = Assert.IsType<ViewResult>(result);
        var model = Assert.IsType<MealsIndexViewModel>(viewResult.Model);
        var meal = Assert.Single(model.Meals);
        Assert.Equal("Visible meal", meal.FoodName);
        Assert.Equal(300, model.TotalCalories);
    }

    [Fact]
    public async Task WeightEdit_ReturnsNotFound_ForAnotherUsersWeightLog()
    {
        await using var database = new SqliteTestDatabase();
        await using var context = await database.CreateContextAsync();
        await SeedUsersAsync(context);
        var otherUsersWeightLog = new WeightLog
        {
            UserId = "user-2",
            Date = DateTime.Today,
            Weight = 90m
        };
        context.WeightLogs.Add(otherUsersWeightLog);
        await context.SaveChangesAsync();
        using var userManager = ControllerTestHelpers.CreateUserManager(context);
        var controller = new WeightController(context, userManager);
        ControllerTestHelpers.SetCurrentUser(controller, "user-1");

        var result = await controller.Edit(otherUsersWeightLog.Id);

        Assert.IsType<NotFoundResult>(result);
    }

    private static async Task SeedUsersAsync(FitnessTracker.Data.ApplicationDbContext context)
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
