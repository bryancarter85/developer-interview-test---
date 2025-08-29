using FluentAssertions;
using Smartwyre.DeveloperTest.Services.RebateProcessors.EligibilityCheckers;
using Smartwyre.DeveloperTest.Types;
using Xunit;
namespace Smartwyre.DeveloperTest.EligibilityChecker.Tests;
public class FixedCashAmountEligibilityCheckerTests
{
    private readonly FixedCashAmountEligibilityChecker _checker = new();

    [Fact]
    public void IsEligible_ReturnsTrue_WhenAllConditionsAreMet()
    {
        var rebate = new Rebate { Amount = 500 };
        var product = new Product { SupportedIncentives = SupportedIncentiveType.FixedCashAmount };
        var request = new CalculateRebateRequest(); 

        var result = _checker.IsEligible(rebate, product, request);

        result.Should().BeTrue();
    }

    [Theory]
    [InlineData(0, SupportedIncentiveType.FixedCashAmount)] 
    [InlineData(100, SupportedIncentiveType.FixedRateRebate)] 
    public void IsEligible_ReturnsFalse_WhenAnyConditionFails(decimal rebateAmount, SupportedIncentiveType incentives)
    {
        var rebate = new Rebate { Amount = rebateAmount };
        var product = new Product { SupportedIncentives = incentives };
        var request = new CalculateRebateRequest();

        var result = _checker.IsEligible(rebate, product, request);

        result.Should().BeFalse();
    }

    [Fact]
    public void IsEligible_ReturnsFalse_WhenRebateIsNull()
    {
        var product = new Product { SupportedIncentives = SupportedIncentiveType.FixedCashAmount };
        var request = new CalculateRebateRequest();

        var result = _checker.IsEligible(null, product, request);

        result.Should().BeFalse();
    }

    [Fact]
    public void IsEligible_ReturnsFalse_WhenProductIsNull()
    {
        var rebate = new Rebate { Amount = 500 };
        var request = new CalculateRebateRequest();

        var result = _checker.IsEligible(rebate, null, request);

        result.Should().BeFalse();
    }
}