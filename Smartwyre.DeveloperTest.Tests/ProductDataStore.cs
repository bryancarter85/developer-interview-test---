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
 
    public class ProductDataStoreTests
    {
        private AppDbContext CreateDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            var context = new AppDbContext(options);
            context.Products.Add(new Product { Identifier = "P001", Uom= "Test uom" });
            context.SaveChanges();
            return context;
        }

        [Fact]
        public void GetProduct_ReturnsProduct_WhenIdentifierExists()
        {
            var context = CreateDbContext();
            var store = new ProductDataStore(context);

            var result = store.GetProduct("P001");

            result.Should().NotBeNull();
            result.Identifier.Should().Be("P001");
        }

        [Fact]
        public void GetProduct_ReturnsNull_WhenIdentifierDoesNotExist()
        {
            var context = CreateDbContext();
            var store = new ProductDataStore(context);

            var result = store.GetProduct("P999");

            result.Should().BeNull();
        }
    }
}
