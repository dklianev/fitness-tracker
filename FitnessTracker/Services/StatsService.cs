using FitnessTracker.Data;
using FitnessTracker.Extensions;
using FitnessTracker.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace FitnessTracker.Services;

public class StatsService : IStatsService
{
    private readonly ApplicationDbContext _context;
    private readonly IBmiCalculator _bmiCalculator;

    public StatsService(ApplicationDbContext context, IBmiCalculator bmiCalculator)
    {
        _context = context;
        _bmiCalculator = bmiCalculator;
    }

    public async Task<DashboardViewModel> GetDashboardAsync(string userId)
    {
        var today = DateTime.Today;
        var tomorrow = today.AddDays(1);
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);
        if (user is null)
        {
            return new DashboardViewModel();
        }

        var currentWeight = await _context.WeightLogs
            .Where(w => w.UserId == userId)
            .OrderByDescending(w => w.Date)
            .Select(w => (decimal?)w.Weight)
            .FirstOrDefaultAsync() ?? user.Weight;

        var bmi = _bmiCalculator.Calculate(currentWeight, user.Height);

        var recentWorkouts = await _context.Workouts
            .Where(w => w.UserId == userId)
            .OrderByDescending(w => w.Date)
            .Take(5)
            .Select(w => new DashboardWorkoutItemViewModel
            {
                Id = w.Id,
                Date = w.Date,
                DurationMinutes = w.DurationMinutes,
                Calories = w.TotalCalories
            })
            .ToListAsync();

        var todaysMealRows = await _context.Meals
            .Where(m => m.UserId == userId && m.Date >= today && m.Date < tomorrow)
            .OrderBy(m => m.MealType)
            .ToListAsync();

        var todaysMeals = todaysMealRows
            .Select(m => new DashboardMealItemViewModel
            {
                MealType = m.MealType.GetDisplayName(),
                FoodName = m.FoodName,
                Calories = m.Calories
            })
            .ToList();

        var todaysWorkoutRows = await _context.Workouts
            .Where(w => w.UserId == userId && w.Date >= today && w.Date < tomorrow)
            .Select(w => new { w.TotalCalories })
            .ToListAsync();

        return new DashboardViewModel
        {
            TodaysWorkouts = todaysWorkoutRows.Count,
            TodaysCaloriesIn = await _context.Meals.Where(m => m.UserId == userId && m.Date >= today && m.Date < tomorrow).SumAsync(m => (int?)m.Calories) ?? 0,
            TodaysCaloriesOut = todaysWorkoutRows.Sum(w => w.TotalCalories),
            CurrentWeight = currentWeight,
            Bmi = bmi,
            BmiCategory = _bmiCalculator.GetCategory(bmi),
            RecentWorkouts = recentWorkouts,
            TodaysMeals = todaysMeals
        };
    }

    public async Task<DashboardChartsViewModel> GetDashboardChartsAsync(string userId)
    {
        var today = DateTime.Today;
        var weekStart = today.AddDays(-6);
        var workoutRows = await _context.Workouts
            .Where(w => w.UserId == userId && w.Date >= weekStart && w.Date < today.AddDays(1))
            .Select(w => new { w.Date, w.TotalCalories })
            .ToListAsync();

        var workouts = workoutRows
            .GroupBy(w => w.Date.Date)
            .Select(g => new { Date = g.Key, Calories = g.Sum(w => w.TotalCalories) })
            .ToList();

        var weekLabels = Enumerable.Range(0, 7).Select(i => weekStart.AddDays(i)).ToList();
        var burned = weekLabels
            .Select(day => workouts.Where(w => w.Date == day.Date).Sum(w => w.Calories))
            .ToList();

        var weights = await _context.WeightLogs
            .Where(w => w.UserId == userId)
            .OrderByDescending(w => w.Date)
            .Take(30)
            .Select(w => new { w.Date, w.Weight })
            .ToListAsync();
        weights = weights.OrderBy(w => w.Date).ToList();

        return new DashboardChartsViewModel
        {
            WeekLabels = weekLabels.Select(d => d.ToString("dd.MM")).ToList(),
            BurnedCalories = burned,
            WeightLabels = weights.Select(w => w.Date.ToString("dd.MM")).ToList(),
            WeightValues = weights.Select(w => w.Weight).ToList()
        };
    }

    public async Task<AdminStatsViewModel> GetAdminStatsAsync()
    {
        var popularExercise = await _context.WorkoutExercises
            .GroupBy(we => we.Exercise.Name)
            .Select(g => new { Name = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .Select(x => x.Name)
            .FirstOrDefaultAsync();

        return new AdminStatsViewModel
        {
            TotalUsers = await _context.Users.CountAsync(),
            TotalWorkouts = await _context.Workouts.CountAsync(),
            TotalExercises = await _context.Exercises.CountAsync(),
            TotalMeals = await _context.Meals.CountAsync(),
            MostPopularExercise = popularExercise ?? "Няма данни"
        };
    }
}
