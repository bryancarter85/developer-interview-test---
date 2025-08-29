using FluentAssertions;
using Smartwyre.DeveloperTest.Services.RebateProcessors.RebateCalculators;
using Smartwyre.DeveloperTest.Types;
using Xunit;

namespace Smartwyre.DeveloperTest.Calculator.Tests;
public class FixedCashAmountCalculatorTests
{
    private readonly FixedCashAmountCalculator _calculator = new();

    [Fact]
    public void Calculate_ReturnsRebateAmount_WhenInputsAreValid()
    {
        var rebate = new Rebate { Amount = 250 };
        var product = new Product(); // Not used
        var request = new CalculateRebateRequest(); // Not used

        var result = _calculator.Calculate(rebate, product, request);

        result.Should().Be(250);
    }

    [Fact]
    public void Calculate_ReturnsZero_WhenRebateAmountIsZero()
    {
        var rebate = new Rebate { Amount = 0 };
        var product = new Product();
        var request = new CalculateRebateRequest();

        var result = _calculator.Calculate(rebate, product, request);

        result.Should().Be(0);
    }

    [Fact]
    public void Calculate_ReturnsNegativeAmount_WhenRebateAmountIsNegative()
    {
        var rebate = new Rebate { Amount = -100 };
        var product = new Product();
        var request = new CalculateRebateRequest();

        var result = _calculator.Calculate(rebate, product, request);

        result.Should().Be(-100);
    }

    [Fact]
    public void IncentiveType_ShouldBeFixedCashAmount()
    {
        _calculator.IncentiveType.Should().Be(IncentiveType.FixedCashAmount);
    }
}