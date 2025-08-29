using Smartwyre.DeveloperTest.Types;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smartwyre.DeveloperTest.Services.RebateProcessors.EligibilityCheckers
{
    public class FixedRateRebateEligibilityChecker : IRebateEligibilityChecker
    {
        public IncentiveType IncentiveType => IncentiveType.FixedRateRebate;

        public bool IsEligible(Rebate rebate, Product product, CalculateRebateRequest request)
        {
            return rebate != null &&
                   product != null &&
                   rebate.Percentage > 0 &&
                   product.Price > 0 &&
                   request.Volume > 0 &&
                   product.SupportedIncentives.HasFlag(SupportedIncentiveType.FixedRateRebate);
        }
    }
}
