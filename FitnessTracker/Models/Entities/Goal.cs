using FitnessTracker.Models.Enums;

namespace FitnessTracker.Models.Entities;

public class Goal
{
    public int Id { get; set; }

    public string UserId { get; set; } = string.Empty;

    public ApplicationUser User { get; set; } = null!;

    public GoalType GoalType { get; set; }

    public decimal TargetValue { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime? TargetDate { get; set; }

    public bool IsAchieved { get; set; }
}
