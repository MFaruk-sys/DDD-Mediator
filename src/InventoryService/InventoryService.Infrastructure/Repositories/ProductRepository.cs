using Microsoft.Extensions.Logging;
using InventoryService.Domain.Entities;
using InventoryService.Domain.Repositories;
using InventoryService.Infrastructure.Persistence;
using System.Threading.Tasks;
using System;

namespace InventoryService.Infrastructure.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly InventoryDbContext _context;
    private readonly ILogger<ProductRepository> _logger;

    public ProductRepository(InventoryDbContext context, ILogger<ProductRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Product> GetByIdAsync(Guid id)
    {
        _logger.LogInformation("Retrieving product with ID: {ProductId}", id);
        return await _context.Products.FindAsync(id);
    }

    public async Task AddAsync(Product product)
    {
        _logger.LogInformation("Adding product with ID: {ProductId}", product.Id);
        _context.Products.Add(product);
        await _context.SaveChangesAsync();
    }
}