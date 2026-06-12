namespace FitnessTracker.Models.ViewModels;

public class DashboardViewModel
{
    public int TodaysWorkouts { get; set; }

    public int TodaysCaloriesIn { get; set; }

    public decimal TodaysCaloriesOut { get; set; }

    public decimal? CurrentWeight { get; set; }

    public decimal? Bmi { get; set; }

    public string? BmiCategory { get; set; }

    public IReadOnlyList<DashboardWorkoutItemViewModel> RecentWorkouts { get; set; } = [];

    public IReadOnlyList<DashboardMealItemViewModel> TodaysMeals { get; set; } = [];
}

public class DashboardWorkoutItemViewModel
{
    public int Id { get; set; }

    public DateTime Date { get; set; }

    public int DurationMinutes { get; set; }

    public decimal Calories { get; set; }
}

public class DashboardMealItemViewModel
{
    public string MealType { get; set; } = string.Empty;

    public string FoodName { get; set; } = string.Empty;

    public int Calories { get; set; }
}

public class DashboardChartsViewModel
{
    public IReadOnlyList<string> WeekLabels { get; set; } = [];

    public IReadOnlyList<decimal> BurnedCalories { get; set; } = [];

    public IReadOnlyList<string> WeightLabels { get; set; } = [];

    public IReadOnlyList<decimal> WeightValues { get; set; } = [];
}

public class AdminStatsViewModel
{
    public int TotalUsers { get; set; }

    public int TotalWorkouts { get; set; }

    public string MostPopularExercise { get; set; } = "Няма данни";

    public int TotalExercises { get; set; }

    public int TotalMeals { get; set; }
}
