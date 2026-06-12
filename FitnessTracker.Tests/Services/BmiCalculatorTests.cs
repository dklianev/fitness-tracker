using FitnessTracker.Services;

namespace FitnessTracker.Tests.Services;

public class BmiCalculatorTests
{
    private readonly BmiCalculator _calculator = new();

    [Fact]
    public void Calculate_ReturnsRoundedBmi_WhenHeightAndWeightAreValid()
    {
        var result = _calculator.Calculate(82m, 180);

        Assert.Equal(25.3m, result);
    }

    public static IEnumerable<object?[]> InvalidInputCases()
    {
        yield return [null, 180];
        yield return [82m, null];
        yield return [82m, 0];
        yield return [82m, -10];
    }

    public static IEnumerable<object?[]> BmiCategoryCases()
    {
        yield return [null, "Няма данни"];
        yield return [18.4m, "Поднормено тегло"];
        yield return [22.0m, "Нормално тегло"];
        yield return [27.5m, "Наднормено тегло"];
        yield return [31.0m, "Затлъстяване"];
    }

    [Theory]
    [MemberData(nameof(InvalidInputCases))]
    public void Calculate_ReturnsNull_WhenInputIsMissingOrInvalid(decimal? weight, int? height)
    {
        var result = _calculator.Calculate(weight, height);

        Assert.Null(result);
    }

    [Theory]
    [MemberData(nameof(BmiCategoryCases))]
    public void GetCategory_ReturnsBulgarianBmiCategory(decimal? bmi, string expected)
    {
        var result = _calculator.GetCategory(bmi);

        Assert.Equal(expected, result);
    }
}
