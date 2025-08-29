using Xunit;
using Moq;
using FluentAssertions;
using Smartwyre.DeveloperTest.Services;
using Smartwyre.DeveloperTest.Types;
using Smartwyre.DeveloperTest.Data;
using Smartwyre.DeveloperTest.Services.RebateProcessors.RebateCalculators;
using Smartwyre.DeveloperTest.Services.RebateProcessors.EligibilityCheckers;
using System.Collections.Generic;

namespace Smartwyre.DeveloperTest.Tests;



public class RebateServiceTests
{
    private readonly Mock<IRebateDataStore> _rebateDataStore = new();
    private readonly Mock<IProductDataStore> _productDataStore = new();
    private readonly Mock<IRebateCalculator> _calculator = new();
    private readonly Mock<IRebateEligibilityChecker> _checker = new();

    private RebateService CreateService(IncentiveType incentiveType)
    {
        _calculator.Setup(c => c.IncentiveType).Returns(incentiveType);
        _checker.Setup(c => c.IncentiveType).Returns(incentiveType);

        return new RebateService(
            _rebateDataStore.Object,
            _productDataStore.Object,
            new List<IRebateCalculator> { _calculator.Object },
            new List<IRebateEligibilityChecker> { _checker.Object }
        );
    }

    [Fact]
    public void Calculate_ReturnsFailure_WhenRebateIsNull()
    {
        _rebateDataStore.Setup(r => r.GetRebate(It.IsAny<string>())).Returns((Rebate)null);
        _productDataStore.Setup(p => p.GetProduct(It.IsAny<string>())).Returns(new Product());

        var service = CreateService(IncentiveType.FixedCashAmount);
        var result = service.Calculate(new CalculateRebateRequest());

        result.Success.Should().BeFalse();
    }

    [Fact]
    public void Calculate_ReturnsFailure_WhenProductIsNull()
    {
        _rebateDataStore.Setup(r => r.GetRebate(It.IsAny<string>())).Returns(new Rebate());
        _productDataStore.Setup(p => p.GetProduct(It.IsAny<string>())).Returns((Product)null);

        var service = CreateService(IncentiveType.FixedCashAmount);
        var result = service.Calculate(new CalculateRebateRequest());

        result.Success.Should().BeFalse();
    }

    [Fact]
    public void Calculate_ReturnsFailure_WhenCalculatorIsMissing()
    {
        var service = new RebateService(
            _rebateDataStore.Object,
            _productDataStore.Object,
            new List<IRebateCalculator>(), // No calculator
            new List<IRebateEligibilityChecker> { _checker.Object }
        );

        var rebate = new Rebate { Incentive = IncentiveType.FixedCashAmount };
        _rebateDataStore.Setup(r => r.GetRebate(It.IsAny<string>())).Returns(rebate);
        _productDataStore.Setup(p => p.GetProduct(It.IsAny<string>())).Returns(new Product());

        var result = service.Calculate(new CalculateRebateRequest());

        result.Success.Should().BeFalse();
    }

    [Fact]
    public void Calculate_ReturnsFailure_WhenEligibilityFails()
    {
        var rebate = new Rebate { Incentive = IncentiveType.FixedCashAmount };
        var product = new Product();

        _rebateDataStore.Setup(r => r.GetRebate(It.IsAny<string>())).Returns(rebate);
        _productDataStore.Setup(p => p.GetProduct(It.IsAny<string>())).Returns(product);
        _checker.Setup(c => c.IsEligible(rebate, product, It.IsAny<CalculateRebateRequest>())).Returns(false);

        var service = CreateService(IncentiveType.FixedCashAmount);
        var result = service.Calculate(new CalculateRebateRequest());

        result.Success.Should().BeFalse();
    }

    [Fact]
    public void Calculate_ReturnsSuccess_AndStoresResult_WhenEligible()
    {
        var rebate = new Rebate { Incentive = IncentiveType.FixedCashAmount };
        var product = new Product();
        var request = new CalculateRebateRequest();

        _rebateDataStore.Setup(r => r.GetRebate(It.IsAny<string>())).Returns(rebate);
        _productDataStore.Setup(p => p.GetProduct(It.IsAny<string>())).Returns(product);
        _checker.Setup(c => c.IsEligible(rebate, product, request)).Returns(true);
        _calculator.Setup(c => c.Calculate(rebate, product, request)).Returns(500);

        var service = CreateService(IncentiveType.FixedCashAmount);
        var result = service.Calculate(request);

        result.Success.Should().BeTrue();
        result.CaclulatedAmount.Should().Be(500);

        _rebateDataStore.Verify(r => r.StoreCalculationResult(rebate, 500), Times.Once);
    }
}


