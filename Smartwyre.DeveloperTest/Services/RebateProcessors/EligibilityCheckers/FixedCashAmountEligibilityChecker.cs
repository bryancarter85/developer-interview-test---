using Smartwyre.DeveloperTest.Types;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smartwyre.DeveloperTest.Services.RebateProcessors.EligibilityCheckers
{
    public class FixedCashAmountEligibilityChecker : IRebateEligibilityChecker
    {
        public IncentiveType IncentiveType => IncentiveType.FixedCashAmount;

        public bool IsEligible(Rebate rebate, Product product, CalculateRebateRequest request)
        {
            return rebate != null &&
                   product != null &&
                   rebate.Amount > 0 &&
                   product.SupportedIncentives.HasFlag(SupportedIncentiveType.FixedCashAmount);
        }
    }
}
