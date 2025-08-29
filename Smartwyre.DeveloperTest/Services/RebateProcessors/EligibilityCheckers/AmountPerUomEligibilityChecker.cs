using Smartwyre.DeveloperTest.Types;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smartwyre.DeveloperTest.Services.RebateProcessors.EligibilityCheckers
{
    public class AmountPerUomEligibilityChecker : IRebateEligibilityChecker
    {
        public IncentiveType IncentiveType => IncentiveType.AmountPerUom;

        public bool IsEligible(Rebate rebate, Product product, CalculateRebateRequest request)
        {
            return rebate != null &&
                   product != null &&
                   rebate.Amount > 0 &&
                   request.Volume > 0 &&
                   product.SupportedIncentives.HasFlag(SupportedIncentiveType.AmountPerUom);
        }
    }
}
