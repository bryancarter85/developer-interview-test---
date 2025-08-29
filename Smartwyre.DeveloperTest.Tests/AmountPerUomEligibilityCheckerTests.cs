using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;
using FluentAssertions;
using Smartwyre.DeveloperTest.Types;
using Smartwyre.DeveloperTest.Services.RebateProcessors.EligibilityCheckers;


namespace Smartwyre.DeveloperTest.EligibilityChecker.Tests
{

    public class AmountPerUomEligibilityCheckerTests
    {
        private readonly AmountPerUomEligibilityChecker _checker = new();

        [Fact]
        public void IsEligible_ReturnsTrue_WhenAllConditionsAreMet()
        {
            var rebate = new Rebate { Amount = 100 };
            var product = new Product { SupportedIncentives = SupportedIncentiveType.AmountPerUom };
            var request = new CalculateRebateRequest { Volume = 10 };

            var result = _checker.IsEligible(rebate, product, request);

            result.Should().BeTrue();
        }

        [Theory]
        [InlineData(0, 10, SupportedIncentiveType.AmountPerUom)] // rebate amount is zero
        [InlineData(100, 0, SupportedIncentiveType.AmountPerUom)] // volume is zero
        [InlineData(100, 10, SupportedIncentiveType.FixedRateRebate)] // wrong incentive type
        public void IsEligible_ReturnsFalse_WhenAnyConditionFails(decimal rebateAmount, decimal volume, SupportedIncentiveType incentives)
        {
            var rebate = new Rebate { Amount = rebateAmount };
            var product = new Product { SupportedIncentives = incentives };
            var request = new CalculateRebateRequest { Volume = volume };

            var result = _checker.IsEligible(rebate, product, request);

            result.Should().BeFalse();
        }

        [Fact]
        public void IsEligible_ReturnsFalse_WhenRebateIsNull()
        {
            var product = new Product { SupportedIncentives = SupportedIncentiveType.AmountPerUom };
            var request = new CalculateRebateRequest { Volume = 10 };

            var result = _checker.IsEligible(null, product, request);

            result.Should().BeFalse();
        }

        [Fact]
        public void IsEligible_ReturnsFalse_WhenProductIsNull()
        {
            var rebate = new Rebate { Amount = 100 };
            var request = new CalculateRebateRequest { Volume = 10 };

            var result = _checker.IsEligible(rebate, null, request);

            result.Should().BeFalse();
        }
    }
}
