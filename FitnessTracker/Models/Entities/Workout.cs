namespace FitnessTracker.Models.Entities;

public class Workout
{
    public int Id { get; set; }

    public string UserId { get; set; } = string.Empty;

    public ApplicationUser User { get; set; } = null!;

    public DateTime Date { get; set; }

    public int DurationMinutes { get; set; }

    public string? Notes { get; set; }

    public decimal TotalCalories { get; set; }

    public ICollection<WorkoutExercise> WorkoutExercises { get; set; } = new List<WorkoutExercise>();
}
