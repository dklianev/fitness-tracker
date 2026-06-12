using FitnessTracker.Models.Entities;
using FitnessTracker.Models.Enums;
using FitnessTracker.Services;
using FitnessTracker.Tests.TestSupport;

namespace FitnessTracker.Tests.Services;

public class CalorieCalculatorTests
{
    [Fact]
    public async Task CalculateWorkoutCaloriesAsync_ReturnsZero_WhenNoExercisesAreSelected()
    {
        await using var database = new SqliteTestDatabase();
        await using var context = await database.CreateContextAsync();
        var calculator = new CalorieCalculator(context);

        var result = await calculator.CalculateWorkoutCaloriesAsync([], workoutDurationMinutes: 45);

        Assert.Equal(0m, result);
    }

    [Fact]
    public async Task CalculateWorkoutCaloriesAsync_UsesExerciseCaloriesAndExplicitDurations()
    {
        await using var database = new SqliteTestDatabase();
        await using var context = await database.CreateContextAsync();
        var (runningId, cyclingId) = await SeedExercisesAsync(context);
        var calculator = new CalorieCalculator(context);

        var result = await calculator.CalculateWorkoutCaloriesAsync(
            [
                new WorkoutExerciseCalorieInput { ExerciseId = runningId, DurationMinutes = 10 },
                new WorkoutExerciseCalorieInput { ExerciseId = cyclingId, DurationMinutes = 5 }
            ],
            workoutDurationMinutes: 60);

        Assert.Equal(90m, result);
    }

    [Fact]
    public async Task CalculateWorkoutCaloriesAsync_UsesFallbackDuration_WhenExerciseDurationIsMissing()
    {
        await using var database = new SqliteTestDatabase();
        await using var context = await database.CreateContextAsync();
        var (runningId, cyclingId) = await SeedExercisesAsync(context);
        var calculator = new CalorieCalculator(context);

        var result = await calculator.CalculateWorkoutCaloriesAsync(
            [
                new WorkoutExerciseCalorieInput { ExerciseId = runningId },
                new WorkoutExerciseCalorieInput { ExerciseId = cyclingId }
            ],
            workoutDurationMinutes: 60);

        Assert.Equal(390m, result);
    }

    [Fact]
    public async Task CalculateWorkoutCaloriesAsync_IgnoresNonPublicExercises()
    {
        await using var database = new SqliteTestDatabase();
        await using var context = await database.CreateContextAsync();
        var muscleGroup = new MuscleGroup { Name = "Private", Description = "Private exercises" };
        context.MuscleGroups.Add(muscleGroup);
        context.Exercises.Add(new Exercise
        {
            Name = "Private exercise",
            Description = "Not public",
            Difficulty = Difficulty.Beginner,
            MuscleGroup = muscleGroup,
            CaloriesPerMinute = 20m,
            IsPublic = false
        });
        await context.SaveChangesAsync();
        var privateExerciseId = context.Exercises.Single().Id;
        var calculator = new CalorieCalculator(context);

        var result = await calculator.CalculateWorkoutCaloriesAsync(
            [new WorkoutExerciseCalorieInput { ExerciseId = privateExerciseId, DurationMinutes = 30 }],
            workoutDurationMinutes: 30);

        Assert.Equal(0m, result);
    }

    private static async Task<(int RunningId, int CyclingId)> SeedExercisesAsync(FitnessTracker.Data.ApplicationDbContext context)
    {
        var cardio = new MuscleGroup { Name = "Cardio", Description = "Cardio exercises" };
        var running = new Exercise
        {
            Name = "Running",
            Description = "Outdoor running",
            Difficulty = Difficulty.Beginner,
            MuscleGroup = cardio,
            CaloriesPerMinute = 5m,
            IsPublic = true
        };
        var cycling = new Exercise
        {
            Name = "Cycling",
            Description = "Bike training",
            Difficulty = Difficulty.Intermediate,
            MuscleGroup = cardio,
            CaloriesPerMinute = 8m,
            IsPublic = true
        };

        context.MuscleGroups.Add(cardio);
        context.Exercises.AddRange(running, cycling);
        await context.SaveChangesAsync();

        return (running.Id, cycling.Id);
    }
}
