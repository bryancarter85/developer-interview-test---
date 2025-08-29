using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Smartwyre.DeveloperTest.Data;
using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Data.Tests
{

    public class RebateDataStoreTests
    {
        private AppDbContext CreateDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            var context = new AppDbContext(options);
            context.Rebates.Add(new Rebate { Identifier = "R001", Incentive = IncentiveType.FixedCashAmount, Amount = 100 });
            context.SaveChanges();
            return context;
        }

        [Fact]
        public void GetRebate_ReturnsRebate_WhenIdentifierExists()
        {
            var context = CreateDbContext();
            var store = new RebateDataStore(context);

            var result = store.GetRebate("R001");

            result.Should().NotBeNull();
            result.Identifier.Should().Be("R001");
        }

        [Fact]
        public void GetRebate_ReturnsNull_WhenIdentifierDoesNotExist()
        {
            var context = CreateDbContext();
            var store = new RebateDataStore(context);

            var result = store.GetRebate("R999");

            result.Should().BeNull();
        }

        [Fact]
        public void StoreCalculationResult_PersistsRebateCalculation()
        {
            var context = CreateDbContext();
            var store = new RebateDataStore(context);
            var rebate = context.Rebates.First();

            store.StoreCalculationResult(rebate, 250);

            var stored = context.RebateCalculations.FirstOrDefault(rc => rc.RebateIdentifier == rebate.Identifier);

            stored.Should().NotBeNull();
            stored.Amount.Should().Be(250);
            stored.IncentiveType.Should().Be(rebate.Incentive);
        }
    }
}
