using FitnessTracker.Areas.Admin.Controllers;
using FitnessTracker.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FitnessTracker.Tests.Controllers;

public class AuthorizationAttributeTests
{
    [Theory]
    [InlineData(typeof(MealsController))]
    [InlineData(typeof(WeightController))]
    [InlineData(typeof(WorkoutsController))]
    [InlineData(typeof(WorkoutPlansController))]
    [InlineData(typeof(GoalsController))]
    [InlineData(typeof(ProfileController))]
    [InlineData(typeof(FitnessTracker.Controllers.DashboardController))]
    public void UserControllers_RequireAuthenticatedUser(Type controllerType)
    {
        var authorize = controllerType.GetCustomAttributes(typeof(AuthorizeAttribute), inherit: true)
            .Cast<AuthorizeAttribute>()
            .SingleOrDefault();

        Assert.NotNull(authorize);
        Assert.True(string.IsNullOrWhiteSpace(authorize.Roles));
    }

    [Theory]
    [InlineData(typeof(FitnessTracker.Areas.Admin.Controllers.DashboardController))]
    [InlineData(typeof(FitnessTracker.Areas.Admin.Controllers.ExercisesController))]
    [InlineData(typeof(MuscleGroupsController))]
    [InlineData(typeof(UsersController))]
    public void AdminControllers_RequireAdminRole(Type controllerType)
    {
        var authorize = controllerType.GetCustomAttributes(typeof(AuthorizeAttribute), inherit: true)
            .Cast<AuthorizeAttribute>()
            .SingleOrDefault();
        var area = controllerType.GetCustomAttributes(typeof(AreaAttribute), inherit: true)
            .Cast<AreaAttribute>()
            .SingleOrDefault();

        Assert.NotNull(authorize);
        Assert.Equal("Admin", authorize.Roles);
        Assert.NotNull(area);
        Assert.Equal("Admin", area.RouteValue);
    }

    [Fact]
    public void PublicExercisesController_AllowsAnonymousAccess()
    {
        var allowAnonymous = typeof(FitnessTracker.Controllers.ExercisesController)
            .GetCustomAttributes(typeof(AllowAnonymousAttribute), inherit: true)
            .Cast<AllowAnonymousAttribute>()
            .SingleOrDefault();

        Assert.NotNull(allowAnonymous);
    }
}
