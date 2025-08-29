using FluentAssertions;
using Smartwyre.DeveloperTest.Services.RebateProcessors.EligibilityCheckers;
using Smartwyre.DeveloperTest.Types;
using Xunit;
namespace Smartwyre.DeveloperTest.EligibilityChecker.Tests;
public class FixedRateRebateEligibilityCheckerTests
{
    private readonly FixedRateRebateEligibilityChecker _checker = new();

    [Fact]
    public void IsEligible_ReturnsTrue_WhenAllConditionsAreMet()
    {
        var rebate = new Rebate { Percentage = 0.1m };
        var product = new Product
        {
            Price = 100,
            SupportedIncentives = SupportedIncentiveType.FixedRateRebate
        };
        var request = new CalculateRebateRequest { Volume = 5 };

        var result = _checker.IsEligible(rebate, product, request);

        result.Should().BeTrue();
    }

    [Theory]
    [InlineData(0, 100, 5)]    // Percentage is zero
    [InlineData(0.1, 0, 5)]    // Price is zero
    [InlineData(0.1, 100, 0)]  // Volume is zero
    public void IsEligible_ReturnsFalse_WhenAnyNumericConditionFails(decimal percentage, decimal price, decimal volume)
    {
        var rebate = new Rebate { Percentage = percentage };
        var product = new Product
        {
            Price = price,
            SupportedIncentives = SupportedIncentiveType.FixedRateRebate
        };
        var request = new CalculateRebateRequest { Volume = volume };

        var result = _checker.IsEligible(rebate, product, request);

        result.Should().BeFalse();
    }

    [Fact]
    public void IsEligible_ReturnsFalse_WhenIncentiveTypeDoesNotMatch()
    {
        var rebate = new Rebate { Percentage = 0.1m };
        var product = new Product
        {
            Price = 100,
            SupportedIncentives = SupportedIncentiveType.FixedCashAmount // Wrong flag
        };
        var request = new CalculateRebateRequest { Volume = 5 };

        var result = _checker.IsEligible(rebate, product, request);

        result.Should().BeFalse();
    }

    [Fact]
    public void IsEligible_ReturnsFalse_WhenRebateIsNull()
    {
        var product = new Product
        {
            Price = 100,
            SupportedIncentives = SupportedIncentiveType.FixedRateRebate
        };
        var request = new CalculateRebateRequest { Volume = 5 };

        var result = _checker.IsEligible(null, product, request);

        result.Should().BeFalse();
    }

    [Fact]
    public void IsEligible_ReturnsFalse_WhenProductIsNull()
    {
        var rebate = new Rebate { Percentage = 0.1m };
        var request = new CalculateRebateRequest { Volume = 5 };

        var result = _checker.IsEligible(rebate, null, request);

        result.Should().BeFalse();
    }
}