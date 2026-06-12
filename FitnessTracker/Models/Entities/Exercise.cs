using FitnessTracker.Models.Enums;

namespace FitnessTracker.Models.Entities;

public class Exercise
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public int MuscleGroupId { get; set; }

    public MuscleGroup MuscleGroup { get; set; } = null!;

    public Difficulty Difficulty { get; set; }

    public decimal CaloriesPerMinute { get; set; }

    public string? ImageUrl { get; set; }

    public bool IsPublic { get; set; } = true;

    public ICollection<WorkoutExercise> WorkoutExercises { get; set; } = new List<WorkoutExercise>();

    public ICollection<WorkoutPlanExercise> WorkoutPlanExercises { get; set; } = new List<WorkoutPlanExercise>();
}
