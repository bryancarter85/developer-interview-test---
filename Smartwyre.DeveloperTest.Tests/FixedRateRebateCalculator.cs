using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentAssertions;
using Smartwyre.DeveloperTest.Services.RebateProcessors.RebateCalculators;
using Smartwyre.DeveloperTest.Types;
using Xunit;

namespace Smartwyre.DeveloperTest.Calculator.Tests
{
   

    public class FixedRateRebateCalculatorTests
    {
        private readonly FixedRateRebateCalculator _calculator = new();

        [Fact]
        public void Calculate_ReturnsCorrectAmount_WhenInputsAreValid()
        {
            var rebate = new Rebate { Percentage = 0.1m };
            var product = new Product { Price = 200 };
            var request = new CalculateRebateRequest { Volume = 3 };

            var result = _calculator.Calculate(rebate, product, request);

            result.Should().Be(60); // 200 * 0.1 * 3
        }

        [Theory]
        [InlineData(0.1, 0, 3, 0)]   // Price is zero
        [InlineData(0.1, 200, 0, 0)] // Volume is zero
        [InlineData(0, 200, 3, 0)]   // Percentage is zero
        public void Calculate_ReturnsZero_WhenAnyFactorIsZero(decimal percentage, decimal price, decimal volume, decimal expected)
        {
            var rebate = new Rebate { Percentage = percentage };
            var product = new Product { Price = price };
            var request = new CalculateRebateRequest { Volume = volume };

            var result = _calculator.Calculate(rebate, product, request);

            result.Should().Be(expected);
        }

        [Fact]
        public void Calculate_ReturnsNegativeAmount_WhenVolumeIsNegative()
        {
            var rebate = new Rebate { Percentage = 0.1m };
            var product = new Product { Price = 200 };
            var request = new CalculateRebateRequest { Volume = -2 };

            var result = _calculator.Calculate(rebate, product, request);

            result.Should().Be(-40); // 200 * 0.1 * -2
        }

        [Fact]
        public void IncentiveType_ShouldBeFixedRateRebate()
        {
            _calculator.IncentiveType.Should().Be(IncentiveType.FixedRateRebate);
        }
    }
}
