namespace FitnessTracker.Services;

public interface ICalorieCalculator
{
    Task<decimal> CalculateWorkoutCaloriesAsync(IEnumerable<WorkoutExerciseCalorieInput> exercises, int workoutDurationMinutes);
}

public class WorkoutExerciseCalorieInput
{
    public int ExerciseId { get; set; }

    public int? DurationMinutes { get; set; }
}
