using System;
using System.Collections.Generic;
using System.Linq;
using CarExpensesTracker.Models;
using CarExpensesTracker.Services;
using Xunit;

namespace CarExpensesTracker.Tests;

public class ReportServiceTests
{
    [Fact]
    public void GrandTotal_EmptyLists_ReturnsZero()
    {
        var from = new DateTime(2026, 1, 1);
        var to = new DateTime(2026, 12, 31);

        var total = ReportService.GrandTotal(
            new List<FuelRecord>(),
            new List<ServiceRecord>(),
            new List<OtherExpense>(),
            from,
            to);

        Assert.Equal(0m, total);
    }

    [Fact]
    public void GrandTotal_AllCategoriesWithinPeriod_SumsCorrectly()
    {
        var from = new DateTime(2026, 5, 1);
        var to = new DateTime(2026, 5, 31);

        var fuel = new List<FuelRecord>
        {
            new() { Date = new DateTime(2026, 5, 10), Liters = 20m, PricePerLiter = 50m }
        };
        var service = new List<ServiceRecord>
        {
            new() { Date = new DateTime(2026, 5, 15), Cost = 1500m }
        };
        var other = new List<OtherExpense>
        {
            new() { Date = new DateTime(2026, 5, 20), Amount = 300m }
        };

        var total = ReportService.GrandTotal(fuel, service, other, from, to);

        Assert.Equal(2800m, total);
    }

    [Fact]
    public void GrandTotal_ExcludesRecordsOutsidePeriod()
    {
        var from = new DateTime(2026, 5, 1);
        var to = new DateTime(2026, 5, 31);

        var fuel = new List<FuelRecord>
        {
            new() { Date = new DateTime(2026, 4, 30), Liters = 10m, PricePerLiter = 50m },
            new() { Date = new DateTime(2026, 5, 10), Liters = 20m, PricePerLiter = 50m },
            new() { Date = new DateTime(2026, 6, 1), Liters = 30m, PricePerLiter = 50m }
        };

        var total = ReportService.GrandTotal(
            fuel,
            new List<ServiceRecord>(),
            new List<OtherExpense>(),
            from,
            to);

        Assert.Equal(1000m, total);
    }

    [Fact]
    public void GetCategoryTotals_EmptyLists_ReturnsZeroTotals()
    {
        var from = new DateTime(2026, 1, 1);
        var to = new DateTime(2026, 12, 31);

        var result = ReportService.GetCategoryTotals(
            new List<FuelRecord>(),
            new List<ServiceRecord>(),
            new List<OtherExpense>(),
            from,
            to);

        Assert.All(result, item => Assert.Equal(0m, item.Total));
    }

    [Fact]
    public void GetCategoryTotals_CalculatesEachCategorySeparately()
    {
        var from = new DateTime(2026, 5, 1);
        var to = new DateTime(2026, 5, 31);

        var fuel = new List<FuelRecord>
        {
            new() { Date = new DateTime(2026, 5, 5), Liters = 10m, PricePerLiter = 55m },
            new() { Date = new DateTime(2026, 5, 12), Liters = 20m, PricePerLiter = 50m }
        };
        var service = new List<ServiceRecord>
        {
            new() { Date = new DateTime(2026, 5, 18), Cost = 2200m }
        };
        var other = new List<OtherExpense>
        {
            new() { Date = new DateTime(2026, 5, 25), Amount = 450m }
        };

        var result = ReportService.GetCategoryTotals(fuel, service, other, from, to).ToList();

        Assert.Equal(4200m, result.Sum(x => x.Total));
        Assert.Contains(result, x => x.Total == 1550m);
        Assert.Contains(result, x => x.Total == 2200m);
        Assert.Contains(result, x => x.Total == 450m);
    }

    [Fact]
    public void GetCategoryTotals_IncludesBoundaryDates()
    {
        var from = new DateTime(2026, 5, 1);
        var to = new DateTime(2026, 5, 31);

        var fuel = new List<FuelRecord>
        {
            new() { Date = from, Liters = 10m, PricePerLiter = 50m },
            new() { Date = to, Liters = 10m, PricePerLiter = 60m }
        };

        var result = ReportService.GetCategoryTotals(
            fuel,
            new List<ServiceRecord>(),
            new List<OtherExpense>(),
            from,
            to).ToList();

        Assert.Equal(1100m, result.Sum(x => x.Total));
    }

    [Fact]
    public void GetMonthlyTotals_EmptyLists_ReturnsZeroTotals()
    {
        var from = new DateTime(2026, 5, 1);
        var to = new DateTime(2026, 6, 30);

        var result = ReportService.GetMonthlyTotals(
            new List<FuelRecord>(),
            new List<ServiceRecord>(),
            new List<OtherExpense>(),
            from,
            to);

        Assert.All(result, m => Assert.Equal(0m, m.Total));
    }

    [Fact]
    public void GetMonthlyTotals_GroupsExpensesByMonth()
    {
        var from = new DateTime(2026, 5, 1);
        var to = new DateTime(2026, 6, 30);

        var fuel = new List<FuelRecord>
        {
            new() { Date = new DateTime(2026, 5, 10), Liters = 20m, PricePerLiter = 50m },
            new() { Date = new DateTime(2026, 6, 15), Liters = 10m, PricePerLiter = 60m }
        };
        var other = new List<OtherExpense>
        {
            new() { Date = new DateTime(2026, 5, 20), Amount = 250m }
        };

        var result = ReportService.GetMonthlyTotals(
            fuel,
            new List<ServiceRecord>(),
            other,
            from,
            to).ToList();

        var may = result.First(m => m.Year == 2026 && m.Month == 5);
        var june = result.First(m => m.Year == 2026 && m.Month == 6);

        Assert.Equal(1250m, may.Total);
        Assert.Equal(600m, june.Total);
    }

    [Fact]
    public void GetMonthlyTotals_SingleMonth_CalculatesTotalCorrectly()
    {
        var from = new DateTime(2026, 7, 1);
        var to = new DateTime(2026, 7, 31);

        var service = new List<ServiceRecord>
        {
            new() { Date = new DateTime(2026, 7, 5), Cost = 1200m },
            new() { Date = new DateTime(2026, 7, 25), Cost = 800m }
        };

        var result = ReportService.GetMonthlyTotals(
            new List<FuelRecord>(),
            service,
            new List<OtherExpense>(),
            from,
            to).ToList();

        var july = result.First(m => m.Year == 2026 && m.Month == 7);
        Assert.Equal(2000m, july.Total);
    }
}
