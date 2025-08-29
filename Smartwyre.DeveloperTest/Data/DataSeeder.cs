using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Smartwyre.DeveloperTest.Types;


namespace Smartwyre.DeveloperTest.Data
{
  

    public class DataSeeder
    {
        private readonly AppDbContext _context;

        public DataSeeder(AppDbContext context)
        {
            _context = context;
        }

        public void Seed()
        {
            if (!_context.Products.Any())
            {
                var products = new List<Product>
            {
                new Product { Id = 1, Identifier = "P1", Price = 100, Uom = "kg", SupportedIncentives = SupportedIncentiveType.FixedRateRebate | SupportedIncentiveType.FixedCashAmount },
                new Product { Id = 2, Identifier = "P2", Price = 50, Uom = "litre", SupportedIncentives = SupportedIncentiveType.AmountPerUom },
                new Product { Id = 3, Identifier = "P3", Price = 75, Uom = "box", SupportedIncentives = SupportedIncentiveType.FixedCashAmount },
                new Product { Id = 4, Identifier = "P4", Price = 120, Uom = "kg", SupportedIncentives = SupportedIncentiveType.FixedRateRebate }
            };

                _context.Products.AddRange(products);
            }

            if (!_context.Rebates.Any())
            {
                var rebates = new List<Rebate>
            {
                new Rebate { Identifier = "R1", Incentive = IncentiveType.FixedRateRebate, Percentage = 0.1m },
                new Rebate { Identifier = "R2", Incentive = IncentiveType.AmountPerUom, Amount = 5m },
                new Rebate { Identifier = "R3", Incentive = IncentiveType.FixedCashAmount, Amount = 20m },
                new Rebate { Identifier = "R4", Incentive = IncentiveType.FixedRateRebate, Percentage = 0.15m },
                new Rebate { Identifier = "R5", Incentive = IncentiveType.AmountPerUom, Amount = 3.5m }
            };

                _context.Rebates.AddRange(rebates);
            }

            _context.SaveChanges();
        }
    }
}
