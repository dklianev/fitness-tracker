using FitnessTracker.Models.Entities;
using FitnessTracker.Models.Enums;
using FitnessTracker.Services;
using FitnessTracker.Tests.TestSupport;

namespace FitnessTracker.Tests.Integration;

public class StatsServiceTests
{
    [Fact]
    public async Task GetDashboardAsync_ReturnsOnlyRequestedUsersDailyTotals()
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
                FoodName = "Oats",
                Calories = 400,
                Protein = 20,
                Carbs = 50,
                Fat = 10
            },
            new Meal
            {
                UserId = "user-2",
                Date = DateTime.Today,
                MealType = MealType.Breakfast,
                FoodName = "Other user meal",
                Calories = 999,
                Protein = 1,
                Carbs = 1,
                Fat = 1
            });
        context.Workouts.AddRange(
            new Workout
            {
                UserId = "user-1",
                Date = DateTime.Today,
                DurationMinutes = 45,
                TotalCalories = 300
            },
            new Workout
            {
                UserId = "user-2",
                Date = DateTime.Today,
                DurationMinutes = 90,
                TotalCalories = 900
            });
        await context.SaveChangesAsync();
        var service = new StatsService(context, new BmiCalculator());

        var result = await service.GetDashboardAsync("user-1");

        Assert.Equal(1, result.TodaysWorkouts);
        Assert.Equal(400, result.TodaysCaloriesIn);
        Assert.Equal(300m, result.TodaysCaloriesOut);
        Assert.Single(result.TodaysMeals);
        Assert.Equal("Oats", result.TodaysMeals[0].FoodName);
    }

    [Fact]
    public async Task GetDashboardChartsAsync_ReturnsSevenDayCaloriesAndWeightTrend()
    {
        await using var database = new SqliteTestDatabase();
        await using var context = await database.CreateContextAsync();
        await SeedUsersAsync(context);
        context.Workouts.AddRange(
            new Workout
            {
                UserId = "user-1",
                Date = DateTime.Today.AddDays(-1),
                DurationMinutes = 30,
                TotalCalories = 200
            },
            new Workout
            {
                UserId = "user-1",
                Date = DateTime.Today,
                DurationMinutes = 45,
                TotalCalories = 350
            },
            new Workout
            {
                UserId = "user-2",
                Date = DateTime.Today,
                DurationMinutes = 60,
                TotalCalories = 999
            });
        context.WeightLogs.AddRange(
            new WeightLog { UserId = "user-1", Date = DateTime.Today.AddDays(-2), Weight = 83m },
            new WeightLog { UserId = "user-1", Date = DateTime.Today, Weight = 82m },
            new WeightLog { UserId = "user-2", Date = DateTime.Today, Weight = 120m });
        await context.SaveChangesAsync();
        var service = new StatsService(context, new BmiCalculator());

        var result = await service.GetDashboardChartsAsync("user-1");

        Assert.Equal(7, result.WeekLabels.Count);
        Assert.Equal(7, result.BurnedCalories.Count);
        Assert.Contains(200m, result.BurnedCalories);
        Assert.Contains(350m, result.BurnedCalories);
        Assert.DoesNotContain(999m, result.BurnedCalories);
        Assert.Equal([83m, 82m], result.WeightValues);
    }

    [Fact]
    public async Task GetAdminStatsAsync_ReturnsMostPopularExercise()
    {
        await using var database = new SqliteTestDatabase();
        await using var context = await database.CreateContextAsync();
        await SeedUsersAsync(context);
        var muscleGroup = new MuscleGroup { Name = "Full Body" };
        var squat = new Exercise
        {
            Name = "Squat",
            Description = "Leg exercise",
            MuscleGroup = muscleGroup,
            Difficulty = Difficulty.Beginner,
            CaloriesPerMinute = 6m,
            IsPublic = true
        };
        var pushUp = new Exercise
        {
            Name = "Push-up",
            Description = "Chest exercise",
            MuscleGroup = muscleGroup,
            Difficulty = Difficulty.Beginner,
            CaloriesPerMinute = 5m,
            IsPublic = true
        };
        var workout = new Workout
        {
            UserId = "user-1",
            Date = DateTime.Today,
            DurationMinutes = 30,
            TotalCalories = 150
        };
        context.MuscleGroups.Add(muscleGroup);
        context.Exercises.AddRange(squat, pushUp);
        context.Workouts.Add(workout);
        await context.SaveChangesAsync();
        context.WorkoutExercises.AddRange(
            new WorkoutExercise { WorkoutId = workout.Id, ExerciseId = squat.Id, Sets = 3, Reps = 10 },
            new WorkoutExercise { WorkoutId = workout.Id, ExerciseId = squat.Id, Sets = 3, Reps = 10 },
            new WorkoutExercise { WorkoutId = workout.Id, ExerciseId = pushUp.Id, Sets = 3, Reps = 12 });
        await context.SaveChangesAsync();
        var service = new StatsService(context, new BmiCalculator());

        var result = await service.GetAdminStatsAsync();

        Assert.Equal("Squat", result.MostPopularExercise);
        Assert.Equal(2, result.TotalExercises);
        Assert.Equal(1, result.TotalWorkouts);
    }

    private static async Task SeedUsersAsync(FitnessTracker.Data.ApplicationDbContext context)
    {
        context.Users.AddRange(
            new ApplicationUser
            {
                Id = "user-1",
                UserName = "user1@fitness.local",
                Email = "user1@fitness.local",
                Height = 180,
                Weight = 82
            },
            new ApplicationUser
            {
                Id = "user-2",
                UserName = "user2@fitness.local",
                Email = "user2@fitness.local",
                Height = 170,
                Weight = 120
            });
        await context.SaveChangesAsync();
    }
}
