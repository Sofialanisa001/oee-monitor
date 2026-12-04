namespace OeeMonitor.Domain.Tests;
using OeeMonitor.Domain.Oee;

public class OeeCalculatorTests
{
    // metodo escenario resultado
    [Fact]
    public void Calculate_Example_Gives78_6()
    {
        // Given
        var input = new OeeInput(PlannedMinutes: 450, DowntimeMinutes: 45, IdealCycleMinutes: 0.5, TotalCount: 729, BadCount: 22);

        // When
        var results = OeeCalculator.Calculate(input);

        // Then
        Assert.False(results.IsSuspicious);
        Assert.Equal(0.900, results.Availability!.Value, 3);
        Assert.Equal(0.900, results.Performance!.Value, 3);
        Assert.Equal(0.970, results.Quality!.Value, 3);
        Assert.Equal(0.786, results.Oee!.Value, 3);
    }

    [Theory]
    [InlineData(450, 45, 0.5, 729, 22)]
    [InlineData(480, 60, 0.25, 1500, 50)]
    [InlineData(420, 0, 1.0, 400, 0)]
    public void Calculate_ShortFormula_EqualsProductOfThreeFactors
    (double plannedMinutes, double downtimeMinutes, double idealCycleMinutes, int totalCount, int badCount)
    {
        var input = new OeeInput(plannedMinutes, downtimeMinutes, idealCycleMinutes, totalCount, badCount);

        var result = OeeCalculator.Calculate(input);
    
        var product = result.Availability!.Value * result.Performance!.Value * result.Quality!.Value;

        Assert.Equal(product, result.Oee!.Value, 6);
    }

    [Fact]
    public void Calculate_ZeroPieces_NoQuality()
    {
        var result = OeeCalculator.Calculate(new OeeInput(PlannedMinutes: 450, DowntimeMinutes: 45, IdealCycleMinutes: 0.5, TotalCount: 0, BadCount: 0));

        Assert.False(result.IsSuspicious);
        Assert.Null(result.Quality);
        Assert.Equal(0, result.Performance);
        Assert.Equal(0, result.Oee);
    }

    [Fact]
    public void Calculate_ZeroPlannedMinutes_NoData()
    {
        // Given
        var result = OeeCalculator.Calculate(new OeeInput(PlannedMinutes: 0, DowntimeMinutes: 0, IdealCycleMinutes: 0.5, TotalCount: 0, BadCount: 0));

        Assert.False(result.IsSuspicious);
        Assert.Null(result.Oee);
        Assert.Null(result.Availability);
    }

    [Fact]
    public void Calculate_PerformanceOver100_IsSuspicious()
    {
        var result = OeeCalculator.Calculate(new OeeInput(PlannedMinutes: 450, DowntimeMinutes: 45, IdealCycleMinutes: 0.5, TotalCount: 900, BadCount: 20));
    
        Assert.True(result.IsSuspicious);
    }

    [Fact]
    public void Calculate_MoreDowntimeThanPlannedMinutes_IsSuspicious()
    {
        var result = OeeCalculator.Calculate(new OeeInput(PlannedMinutes: 450, DowntimeMinutes: 500, IdealCycleMinutes: 0.5, TotalCount: 10, BadCount: 10));
    
        Assert.Equal(0, result.Availability);
        Assert.Null(result.Performance);
        Assert.True(result.IsSuspicious);
    }

    [Theory]
    [InlineData(-1, 0, 0.5, 0, 0)]    // planificado negativo
    [InlineData(450, -1, 0.5, 0, 0)]  // paro negativo
    [InlineData(450, 0, 0, 0, 0)]     // ciclo ideal cero
    [InlineData(450, 0, 0.5, -1, 0)]  // piezas negativas
    [InlineData(450, 0, 0.5, 0, -1)]  // badcount negativas
    public void Calculate_ImpossibleValues_ThrowsException
        (double plannedMinutes, double downtimeMinutes, double idealCycleMinutes, int totalCount, int badCount)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => OeeCalculator.Calculate(new OeeInput(plannedMinutes, downtimeMinutes, idealCycleMinutes, totalCount, badCount)));
    }

    [Fact]
    public void Calculate_MoreBadPiecesThanTotalCount_ZeroQualityAndIsSuspicious()
    {
        var result = OeeCalculator.Calculate(new OeeInput(PlannedMinutes: 450, DowntimeMinutes: 50, IdealCycleMinutes: 0.5, TotalCount: 10, BadCount: 15));

        Assert.True(result.IsSuspicious);
        Assert.Equal(0, result.Quality);
        Assert.Equal(0, result.Oee);
    }

}