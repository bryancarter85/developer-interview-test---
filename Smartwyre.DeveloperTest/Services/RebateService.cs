using Smartwyre.DeveloperTest.Data;
using Smartwyre.DeveloperTest.Services.RebateProcessors.EligibilityCheckers;
using Smartwyre.DeveloperTest.Services.RebateProcessors.RebateCalculators;
using Smartwyre.DeveloperTest.Types;
using System.Collections.Generic;
using System.Linq;

namespace Smartwyre.DeveloperTest.Services;
public class RebateService : IRebateService
{
    private readonly IRebateDataStore _rebateDataStore;
    private readonly IProductDataStore _productDataStore;
    private readonly IEnumerable<IRebateCalculator> _calculators;
    private readonly IEnumerable<IRebateEligibilityChecker> _eligibilityCheckers;

    public RebateService(
        IRebateDataStore rebateDataStore,
        IProductDataStore productDataStore,
        IEnumerable<IRebateCalculator> calculators,
        IEnumerable<IRebateEligibilityChecker> eligibilityCheckers)
    {
        _rebateDataStore = rebateDataStore;
        _productDataStore = productDataStore;
        _calculators = calculators;
        _eligibilityCheckers = eligibilityCheckers;
    }

    public CalculateRebateResult Calculate(CalculateRebateRequest request)
    {
        var rebate = _rebateDataStore.GetRebate(request.RebateIdentifier);
        var product = _productDataStore.GetProduct(request.ProductIdentifier);

        if (rebate == null || product == null)
            return new CalculateRebateResult { Success = false };

        var calculator = _calculators.FirstOrDefault(c => c.IncentiveType == rebate.Incentive);
        var checker = _eligibilityCheckers.FirstOrDefault(c => c.IncentiveType == rebate.Incentive);

        if (calculator == null || checker == null || !checker.IsEligible(rebate, product, request))
            return new CalculateRebateResult { Success = false };

        var amount = calculator.Calculate(rebate, product, request);
        _rebateDataStore.StoreCalculationResult(rebate, amount);

        return new CalculateRebateResult { Success = true, CaclulatedAmount = amount };
    }
}