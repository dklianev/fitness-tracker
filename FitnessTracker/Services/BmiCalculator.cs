namespace FitnessTracker.Services;

public class BmiCalculator : IBmiCalculator
{
    public decimal? Calculate(decimal? weightKg, int? heightCm)
    {
        if (weightKg is null || heightCm is null or <= 0)
        {
            return null;
        }

        var heightMeters = heightCm.Value / 100m;
        return Math.Round(weightKg.Value / (heightMeters * heightMeters), 1);
    }

    public string GetCategory(decimal? bmi)
    {
        if (bmi is null)
        {
            return "Няма данни";
        }

        return bmi.Value switch
        {
            < 18.5m => "Поднормено тегло",
            < 25m => "Нормално тегло",
            < 30m => "Наднормено тегло",
            _ => "Затлъстяване"
        };
    }
}
