using FluentAssertions;
using Smartwyre.DeveloperTest.Services.RebateProcessors.RebateCalculators;
using Smartwyre.DeveloperTest.Types;
using Xunit;

namespace Smartwyre.DeveloperTest.Calculator.Tests;
public class AmountPerUomCalculatorTests
{
    private readonly AmountPerUomCalculator _calculator = new();

    [Fact]
    public void Calculate_ReturnsCorrectAmount_WhenInputsAreValid()
    {
        var rebate = new Rebate { Amount = 100 };
        var product = new Product(); // Not used in calculation
        var request = new CalculateRebateRequest { Volume = 5 };

        var result = _calculator.Calculate(rebate, product, request);

        result.Should().Be(500);
    }

    [Theory]
    [InlineData(0, 10, 0)]   // rebate amount is zero
    [InlineData(100, 0, 0)]  // volume is zero
    [InlineData(0, 0, 0)]    // both are zero
    public void Calculate_ReturnsZero_WhenAmountOrVolumeIsZero(decimal amount, decimal volume, decimal expected)
    {
        var rebate = new Rebate { Amount = amount };
        var product = new Product();
        var request = new CalculateRebateRequest { Volume = volume };

        var result = _calculator.Calculate(rebate, product, request);

        result.Should().Be(expected);
    }

    [Fact]
    public void Calculate_ReturnsNegativeAmount_WhenVolumeIsNegative()
    {
        var rebate = new Rebate { Amount = 100 };
        var product = new Product();
        var request = new CalculateRebateRequest { Volume = -2 };

        var result = _calculator.Calculate(rebate, product, request);

        result.Should().Be(-200);
    }

    [Fact]
    public void IncentiveType_ShouldBeAmountPerUom()
    {
        _calculator.IncentiveType.Should().Be(IncentiveType.AmountPerUom);
    }
}