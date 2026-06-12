namespace FitnessTracker.Models.Entities;

public class WeightLog
{
    public int Id { get; set; }

    public string UserId { get; set; } = string.Empty;

    public ApplicationUser User { get; set; } = null!;

    public DateTime Date { get; set; }

    public decimal Weight { get; set; }
}
