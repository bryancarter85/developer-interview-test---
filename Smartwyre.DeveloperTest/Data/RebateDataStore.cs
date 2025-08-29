using Smartwyre.DeveloperTest.Types;
using System;
using System.Linq;
using Smartwyre.DeveloperTest;

namespace Smartwyre.DeveloperTest.Data;

public class RebateDataStore : IRebateDataStore
{
    private readonly AppDbContext _context;

    public RebateDataStore(AppDbContext context)
    {
        _context = context;
    }

    public Rebate GetRebate(string rebateIdentifier)
    {
        return _context.Rebates.FirstOrDefault(r => r.Identifier == rebateIdentifier);
    }

    public void StoreCalculationResult(Rebate rebate, decimal rebateAmount)
    {
        var calculation = new RebateCalculation
        {
            Identifier = Guid.NewGuid().ToString(),
            RebateIdentifier = rebate.Identifier,
            IncentiveType = rebate.Incentive,
            Amount = rebateAmount
        };

        _context.RebateCalculations.Add(calculation);
        _context.SaveChanges();

        Console.WriteLine($"Stored rebate result: {calculation.Identifier} - Amount: {rebateAmount:C}");
    }
}