using FitnessTracker.Data;
using Microsoft.EntityFrameworkCore;

namespace FitnessTracker.Services;

public class CalorieCalculator : ICalorieCalculator
{
    private readonly ApplicationDbContext _context;

    public CalorieCalculator(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<decimal> CalculateWorkoutCaloriesAsync(IEnumerable<WorkoutExerciseCalorieInput> exercises, int workoutDurationMinutes)
    {
        var exerciseList = exercises.Where(e => e.ExerciseId > 0).ToList();
        if (exerciseList.Count == 0)
        {
            return 0;
        }

        var exerciseIds = exerciseList.Select(e => e.ExerciseId).Distinct().ToList();
        var caloriesMap = await _context.Exercises
            .Where(e => e.IsPublic && exerciseIds.Contains(e.Id))
            .ToDictionaryAsync(e => e.Id, e => e.CaloriesPerMinute);

        var fallbackDuration = Math.Max(1, workoutDurationMinutes / exerciseList.Count);
        var total = exerciseList.Sum(item =>
        {
            var minutes = item.DurationMinutes.GetValueOrDefault(fallbackDuration);
            return caloriesMap.TryGetValue(item.ExerciseId, out var caloriesPerMinute)
                ? caloriesPerMinute * minutes
                : 0;
        });

        return Math.Round(total, 2);
    }
}
