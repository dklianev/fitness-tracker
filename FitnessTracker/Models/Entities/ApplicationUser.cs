using FitnessTracker.Models.Enums;
using Microsoft.AspNetCore.Identity;

namespace FitnessTracker.Models.Entities;

public class ApplicationUser : IdentityUser
{
    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public DateTime? DateOfBirth { get; set; }

    public Gender Gender { get; set; } = Gender.NotSpecified;

    public int? Height { get; set; }

    public decimal? Weight { get; set; }

    public FitnessGoal Goal { get; set; } = FitnessGoal.Maintain;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public bool IsActive { get; set; } = true;

    public ICollection<Workout> Workouts { get; set; } = new List<Workout>();

    public ICollection<Meal> Meals { get; set; } = new List<Meal>();

    public ICollection<WeightLog> WeightLogs { get; set; } = new List<WeightLog>();

    public ICollection<Goal> Goals { get; set; } = new List<Goal>();

    public ICollection<WorkoutPlan> WorkoutPlans { get; set; } = new List<WorkoutPlan>();

    public string FullName => string.Join(" ", new[] { FirstName, LastName }.Where(x => !string.IsNullOrWhiteSpace(x)));
}
