namespace FitnessTracker.Services;

public interface IBmiCalculator
{
    decimal? Calculate(decimal? weightKg, int? heightCm);

    string GetCategory(decimal? bmi);
}
