using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Smartwyre.DeveloperTest.Data;
using Smartwyre.DeveloperTest.Services;
using Smartwyre.DeveloperTest.Services.RebateProcessors.EligibilityCheckers;
using Smartwyre.DeveloperTest.Services.RebateProcessors.RebateCalculators;
using Smartwyre.DeveloperTest.Types;
using System;

namespace Smartwyre.DeveloperTest.Runner;

class Program
{
    static void Main(string[] args)
    {
        var provider = SetupServices();

        var rebateService = provider.GetRequiredService<IRebateService>();
        var rebateStore = provider.GetRequiredService<IRebateDataStore>();
        var productStore = provider.GetRequiredService<IProductDataStore>();

        string rebateId;
        string productId;
        decimal volume;

        // Prompt for valid rebate identifier
        while (true)
        {
            Console.Write("Enter Rebate Identifier: ");
            rebateId = Console.ReadLine()?.Trim();

            if (!string.IsNullOrWhiteSpace(rebateId) && rebateStore.GetRebate(rebateId) != null)
                break;

            Console.WriteLine("Rebate not found. Please enter a valid Rebate Identifier.");
        }

        // Prompt for valid product identifier
        while (true)
        {
            Console.Write("Enter Product Identifier: ");
            productId = Console.ReadLine()?.Trim();

            if (!string.IsNullOrWhiteSpace(productId) && productStore.GetProduct(productId) != null)
                break;

            Console.WriteLine("Product not found. Please enter a valid Product Identifier.");
        }

        // Prompt for volume
        while (true)
        {
            Console.Write("Enter Volume: ");
            var volumeInput = Console.ReadLine();

            if (decimal.TryParse(volumeInput, out volume) && volume > 0)
                break;

            Console.WriteLine("Invalid volume. Please enter a positive number.");
        }

        var request = new CalculateRebateRequest
        {
            RebateIdentifier = rebateId,
            ProductIdentifier = productId,
            Volume = volume
        };

        var result = rebateService.Calculate(request);

        Console.WriteLine();
        if (result.Success)
        {
            Console.WriteLine($"Rebate calculation succeeded. Amount: {result.CaclulatedAmount:C}");
        }
        else
        {
            Console.WriteLine("Rebate calculation failed. Check eligibility or configuration.");
        }




    }
    private static ServiceProvider SetupServices()
    {
        var services = new ServiceCollection();


        services.AddDbContext<AppDbContext>(options =>
            options.UseInMemoryDatabase("SmartwyreDb"));


        services.AddTransient<DataSeeder>();


        services.AddScoped<IRebateDataStore, RebateDataStore>();
        services.AddScoped<IProductDataStore, ProductDataStore>();


        services.AddScoped<IRebateCalculator, AmountPerUomCalculator>();
        services.AddScoped<IRebateCalculator, FixedCashAmountCalculator>();
        services.AddScoped<IRebateCalculator, FixedRateRebateCalculator>();


        services.AddScoped<IRebateEligibilityChecker, AmountPerUomEligibilityChecker>();
        services.AddScoped<IRebateEligibilityChecker, FixedCashAmountEligibilityChecker>();
        services.AddScoped<IRebateEligibilityChecker, FixedRateRebateEligibilityChecker>();


        services.AddScoped<IRebateService, RebateService>();

        var provider = services.BuildServiceProvider();


        using (var scope = provider.CreateScope())
        {
            var seeder = scope.ServiceProvider.GetRequiredService<DataSeeder>();
            seeder.Seed();
        }

        return provider;
    }
}
