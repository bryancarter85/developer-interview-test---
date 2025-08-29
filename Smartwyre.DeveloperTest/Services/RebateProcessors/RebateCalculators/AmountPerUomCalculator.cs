using Smartwyre.DeveloperTest.Types;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smartwyre.DeveloperTest.Services.RebateProcessors.RebateCalculators
{
    public class AmountPerUomCalculator : IRebateCalculator
    {
        public IncentiveType IncentiveType => IncentiveType.AmountPerUom;

        public decimal Calculate(Rebate rebate, Product product, CalculateRebateRequest request)
        {
            return rebate.Amount * request.Volume;
        }
    }
}
