using CarExpensesTracker.ViewModels;
using Xunit;

namespace CarExpensesTracker.Tests;

public class RepairsAndOtherValidationTests
{
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Repairs_EmptyDescription_SetsErrorMessage(string description)
    {
        var vm = new RepairsViewModel
        {
            NewDescription = description,
            NewCost = "1500",
            NewMileage = "120000"
        };

        vm.SaveCommand.Execute(null);

        Assert.Equal("Введіть опис виконаних робіт", vm.ErrorMessage);
    }

    [Theory]
    [InlineData("0")]
    [InlineData("-500")]
    [InlineData("abc")]
    public void Repairs_InvalidCost_SetsErrorMessage(string invalidCost)
    {
        var vm = new RepairsViewModel
        {
            NewDescription = "Заміна масла",
            NewCost = invalidCost,
            NewMileage = "120000"
        };

        vm.SaveCommand.Execute(null);

        Assert.Equal("Вартість має бути додатним числом", vm.ErrorMessage);
    }

    [Theory]
    [InlineData("-1")]
    [InlineData("-100")]
    [InlineData("abc")]
    [InlineData("120.5")]
    public void Repairs_InvalidMileage_SetsErrorMessage(string invalidMileage)
    {
        var vm = new RepairsViewModel
        {
            NewDescription = "Заміна масла",
            NewCost = "1500",
            NewMileage = invalidMileage
        };

        vm.SaveCommand.Execute(null);

        Assert.Equal("Пробіг має бути цілим невід'ємним числом", vm.ErrorMessage);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void OtherExpenses_EmptyType_SetsErrorMessage(string invalidType)
    {
        var vm = new OtherExpensesViewModel
        {
            NewType = invalidType,
            NewAmount = "300"
        };

        vm.SaveCommand.Execute(null);

        Assert.Equal("Оберіть тип витрати", vm.ErrorMessage);
    }

    [Theory]
    [InlineData("0")]
    [InlineData("-100")]
    [InlineData("abc")]
    public void OtherExpenses_InvalidAmount_SetsErrorMessage(string invalidAmount)
    {
        var vm = new OtherExpensesViewModel
        {
            NewType = "Штраф",
            NewAmount = invalidAmount
        };

        vm.SaveCommand.Execute(null);

        Assert.Equal("Сума має бути додатним числом", vm.ErrorMessage);
    }
}
