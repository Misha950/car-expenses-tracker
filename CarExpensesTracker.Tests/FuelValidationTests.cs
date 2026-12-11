using CarExpensesTracker.ViewModels;
using Xunit;

namespace CarExpensesTracker.Tests;

public class FuelValidationTests
{
    [Theory]
    [InlineData("0")]
    [InlineData("-5")]
    [InlineData("-12.5")]
    public void Save_InvalidLiters_SetsErrorMessage(string invalidLiters)
    {
        var vm = new FuelViewModel
        {
            NewLiters = invalidLiters,
            NewPricePerLiter = "55.5",
            NewMileage = "120000"
        };

        vm.SaveCommand.Execute(null);

        Assert.Equal("Літри мають бути додатним числом", vm.ErrorMessage);
    }

    [Theory]
    [InlineData("0")]
    [InlineData("-10")]
    [InlineData("-54.9")]
    public void Save_InvalidPrice_SetsErrorMessage(string invalidPrice)
    {
        var vm = new FuelViewModel
        {
            NewLiters = "40",
            NewPricePerLiter = invalidPrice,
            NewMileage = "120000"
        };

        vm.SaveCommand.Execute(null);

        Assert.Equal("Ціна за літр має бути додатним числом", vm.ErrorMessage);
    }

    [Theory]
    [InlineData("abc")]
    [InlineData("")]
    [InlineData("120.5")]
    public void Save_NonNumericMileage_SetsErrorMessage(string invalidMileage)
    {
        var vm = new FuelViewModel
        {
            NewLiters = "40",
            NewPricePerLiter = "55.5",
            NewMileage = invalidMileage
        };

        vm.SaveCommand.Execute(null);

        Assert.Equal("Пробіг має бути цілим додатним числом", vm.ErrorMessage);
    }

    [Theory]
    [InlineData("0")]
    [InlineData("-100")]
    public void Save_ZeroOrNegativeMileage_SetsErrorMessage(string invalidMileage)
    {
        var vm = new FuelViewModel
        {
            NewLiters = "40",
            NewPricePerLiter = "55.5",
            NewMileage = invalidMileage
        };

        vm.SaveCommand.Execute(null);

        Assert.Equal("Пробіг має бути цілим додатним числом", vm.ErrorMessage);
    }
}
