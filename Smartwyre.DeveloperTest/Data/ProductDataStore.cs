using Smartwyre.DeveloperTest.Types;
using System.Linq;
using Smartwyre.DeveloperTest; 

namespace Smartwyre.DeveloperTest.Data;

public class ProductDataStore : IProductDataStore
{
    private readonly AppDbContext _context;

    public ProductDataStore(AppDbContext context)
    {
        _context = context;
    }

    public Product GetProduct(string productIdentifier)
    {
        return _context.Products.FirstOrDefault(p => p.Identifier == productIdentifier);
    }
}