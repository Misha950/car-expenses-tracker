using Xunit;
using CarExpensesTracker.Models;

public class CalculationTests
{
    [Fact]
    public void TestTotalCostCalculation()
    {
        var record = new FuelRecord { Liters = 10, PricePerLiter = 50.0m };
        Assert.Equal(500.0m, record.TotalCost);
    }

    [Fact]
    public void TestAnotherCalculation()
    {
        var record = new FuelRecord { Liters = 20, PricePerLiter = 45.0m };
        Assert.Equal(900.0m, record.TotalCost);
    }

    [Fact]
    public void TestDecimalTotalCostCalculation()
    {
        var record = new FuelRecord { Liters = 32.5m, PricePerLiter = 54.8m };
        Assert.Equal(1781.00m, record.TotalCost);
    }

    [Fact]
    public void TestZeroLitersCalculation()
    {
        var record = new FuelRecord { Liters = 0m, PricePerLiter = 55.0m };
        Assert.Equal(0m, record.TotalCost);
    }
}
