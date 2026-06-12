using FitnessTracker.Models.Enums;

namespace FitnessTracker.Models.Entities;

public class Meal
{
    public int Id { get; set; }

    public string UserId { get; set; } = string.Empty;

    public ApplicationUser User { get; set; } = null!;

    public DateTime Date { get; set; }

    public MealType MealType { get; set; }

    public string FoodName { get; set; } = string.Empty;

    public int Calories { get; set; }

    public decimal Protein { get; set; }

    public decimal Carbs { get; set; }

    public decimal Fat { get; set; }
}
